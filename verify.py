"""Check the release archive, vanilla references and optionally successful Unity logs."""
import csv
import io
import json
import re
import sys
import zipfile
import zlib
from build import data, root, folder


def check_release():
    with zipfile.ZipFile(root/'Paternoster.zip') as archive:
        assert archive.testzip() is None
        assert all(p.startswith('Paternoster/') and '..' not in p for p in archive.namelist())
        files = {p.removeprefix('Paternoster/'):archive.read(p) for p in archive.namelist()}
    assert len(files)==17 and b'Probe' not in files['Paternoster.dll']
    for part in ('Cabin','Wheel','Link','Bearing'):
        raw=zlib.decompress(files[folder+part+'.Model.timbermesh'])
        assert b'BaseWoodCommon' in raw and b'BaseWoodCommon_Amber' in raw
    assert files['Paternoster.dll'].startswith(b'MZ')
    bp = json.loads(files[folder+'Paternoster.blueprint.json'])
    assert bp['TemplateSpec']['TemplateName']=='Paternoster1'
    assert not bp['BuildingSpec']['PlaceFinished']
    block = bp['BlockObjectSpec']
    assert block['Size']==dict(X=2,Y=1,Z=1) and len(block['Blocks'])==2
    assert all(c['Stackable']=='BlockObject' and c['MatterBelow']=='GroundOrStackable'
               for c in block['Blocks'])
    assert bp['PlaceableBlockObjectSpec']['ToolGroupId']=='Paths'
    mesh = bp['BlockObjectNavMeshSettingsSpec']
    assert mesh['EdgeGroups']==[] and not mesh['GenerateFloorsOnStackable']
    assert 'PathSpec' not in bp and 'BlockObjectWithPathRangeSpec' not in bp
    label = bp['LabeledEntitySpec']
    main = json.loads(files[folder+'PaternosterStart.blueprint.json'])
    assert main['TemplateSpec']['TemplateName']=='PaternosterStart'
    for spec,amounts in ((main,(8,12,6)),(bp,(4,6,2))):
        assert spec['BuildingSpec']['BuildingCost']==[
            {'Id':good,'Amount':count} for good,count in zip(('Log','Plank','MetalBlock'),amounts)]
        assert spec['BuildingSpec']['ScienceCost']==0
    base = main['BlockObjectSpec']
    assert base['Size']==dict(X=2,Y=1,Z=4) and len(base['Blocks'])==8
    for i,cell in enumerate(base['Blocks']):
        assert cell['MatterBelow']==('GroundOrStackable' if i<2 else 'Any')
        assert cell['Stackable']==('BlockObject' if i>=6 else 'None')
        assert cell['Occupations']==block['Blocks'][i%2]['Occupations']
    assert main['BlockObjectNavMeshSettingsSpec']==mesh
    assert bp['PaternosterEntranceSpec']==main['PaternosterEntranceSpec']=={}
    assert bp['PaternosterExtensionSpec']=={} and 'PaternosterExtensionSpec' not in main
    assert main['Children']['#Finished']['CollidersSpec']['BoxColliders'][0]['Size']['Y']==4
    keys = {b['LabeledEntitySpec'][key] for b in (bp,main)
            for key in ('DisplayNameLocKey','DescriptionLocKey')}
    assert files[label['Icon']+'.png'].startswith(b'\x89PNG')
    assert json.loads(files[label['Icon']+'.png.meta.json'])['isSprite']
    for lang in ('deDE','enUS'):
        rows = csv.DictReader(io.StringIO(files[f'Localizations/{lang}_Paternoster.csv'].decode()))
        assert {r['ID'] for r in rows if r['Text']}==keys|{'Andi.Paternoster.Alignment'}
    with zipfile.ZipFile(data/'StreamingAssets/Modding/Blueprints.zip') as base:
        for item in main['BuildingSpec']['BuildingCost']:
            good=item['Id']
            assert json.loads(base.read(f'Goods/Good.{good}.blueprint.json'))['GoodSpec']['Id']==good
        for faction in ('Folktails','IronTeeth'):
            path = f'TemplateCollections/TemplateCollection.Buildings.{faction}.blueprint.json'
            spec = json.loads(files[path])['TemplateCollectionSpec']
            assert spec['CollectionId']==json.loads(base.read(path))['TemplateCollectionSpec']['CollectionId']
            assert spec['Blueprints#append']==[folder+'PaternosterStart.blueprint',folder+'Paternoster.blueprint']
        materials = json.loads(base.read('MaterialCollections/MaterialCollection.Common.blueprint.json'))
        names = {p.split('/')[-1] for p in materials['MaterialCollectionSpec']['Materials']}
        children = bp['Children']
        for model in (children['#Finished'],main['Children']['#Finished'],children['#Unfinished']['Children']['ConstructionBase']):
            raw = zlib.decompress(files[model['TimbermeshSpec']['Model']+'.timbermesh'])
            for name in ('BaseWoodCommon','BaseWoodCommon_Amber'):
                assert name in names and name.encode() in raw
    print('PASS package, recipes, zero research costs, geometry references, no static shaft paths, localizations and collections')


def check_run(path):
    with open(path,encoding='utf-8-sig',errors='replace') as f:
        log = f.read()
    assert 'Exception:' not in log
    if '[Lift] redirect start' in log:
        assert '[Lift] redirect start riders=8' in log
        assert '[Lift] redirect changed=8 completed=8 missed=0 jumps=0 arrived=8' in log
        assert 'motionErrors=0' in log and 'unsupported=0 loadedTurns=0' in log
        assert 'waits=16 boarded=16' in log
        if 'riders=8 repeat=True' in log:
            assert 'arrived=8 refreshed=8' in log
        print('PASS', path, 'eight mid-ride changes, original seats retained, all returned in opposite lane')
        return
    if '[Lift] triple order ' in log:
        reload_deck = '[Lift] deck base=' in log and 'triple reload pending' in log
        if not reload_deck or 'triple district=' in log:
            assert '[Lift] triple district=True' in log and '[Lift] triple district=False' not in log
            assert re.search(r'\[Lift\] triple access .* supply=True .* walk=True ',log)
        assert '[Lift] triple built ' in log and '[Lift] triple finished=True' in log
        assert 'motionErrors=0' in log and 'unsupported=0' in log
        assert re.search(r'cabins up=[1-9]\d* down=[1-9]\d*',log)
        if '[Lift] deck base=' in log:
            assert 'rise=12' in log
            if 'LargeWarehouse.Folktails' in log:
                assert '[Lift] deck finished=True logs=60 planks=80' in log
                assert log.index('triple built ') < log.index('deck paths added after completion') < log.index('deck entrance connected=True')
                checks = [line for line in log.splitlines() if '[Lift] deck entrance ' in line]
                assert len(checks)==2 and all('instant=True reverse=True' in line and 'False' not in line for line in checks)
            else:
                assert 'LargePile.Folktails' in log and '[Lift] deck finished=True logs=6 planks=0' in log
            print('PASS', path, 'building on 5x5 deck, 12 levels above district access')
            return
        assert '[Lift] triple finished=True remaining=14' in log
        print('PASS', path, 'existing order' if 'triple reload pending' in log else 'new order',
              'triple platform completed with ten planks')
        return
    if '[Lift] rescue before ' in log:
        assert '[Lift] sent ' not in log and '[Lift] rescue passed' in log
        ids=set(re.findall(r'\[Lift\] stranded id=([\w-]+)',log))
        assert len(ids)==2
        for event in ('descending','returned'):
            assert ids==set(re.findall(r'\[Lift\] rescue '+event+r' id=([\w-]+)',log))
        events={key:int(value) for key,value in re.findall(
            r'\[Lift\] rescue (before|order|built|route|home) frame=(\d+)',log)}
        assert events['before']<events['order']<events['built']<=events['route']<events['home']
        assert len(re.findall(r'rescue returned .*assigned=True warning=False',log))==2
        assert 'motionErrors=0' in log and 'unsupported=0' in log
        print('PASS', path, 'both stranded beavers descended, rejoined district and cleared alerts',events)
        return
    if '[Lift] platform order ' in log:
        samples=re.findall(r'\[Lift\] trap frame=(\d+) finished=(\w+) up=(\w+) back=(\w+) onTile=(\d+) districtless=(\d+) boarded=(\d+)',log)
        assert samples and all(s[2:4]==('True','False') for s in samples)
        if '[Lift] work count=0 ' in log:
            assert len(samples)>=10 and all(s[1:] == ('False','True','False','0','0','0') for s in samples)
            print('PASS', path, 'no construction without a work position')
        elif '[Lift] sent ' in log or log.count('[Lift] work position ')==1:
            sent=set(re.findall(r'\[Lift\] sent ([\w-]+) from ',log))
            lost=set(re.findall(r'\[Lift\] occupant ([\w-]+) Gestrandet\. Gestrandet alert=True',log))
            assert len(lost)==2
            if sent:
                assert sent==lost and '[Lift] both arrived, AI enabled' in log
            else:
                assert 'assigned=True path=True' in log
                assert samples[0][1:]==('False','True','False','0','0','0')
                assert any(s[1]=='False' and s[4]=='2' for s in samples)
            assert len(samples)>=3 and all(s[1:]==('True','True','False','2','2','2') for s in samples[-3:])
            assert 'exitTop=2 exitBottom=0' in log and 'motionErrors=0' in log
            print('PASS', path, 'test destinations' if sent else 'autonomous construction',
                  'both stranded with native alerts')
        else:
            print('OBSERVED', path, 'autonomous construction, finished, on tile, districtless, boarded',
                  samples[-1][1],*samples[-1][4:])
        return
    if '[Lift] single checks passed' in log:
        for marker in ('rail h=1 lanes=1 open=True','one-way bare tile passed','one-way arrived',
                       'return via higher floor','transfer arrived','stairs return passed','isolated '):
            assert '[Lift] '+marker in log,marker
        if '[Lift] isolated on mesh=' in log:
            assert '[Lift] isolated on mesh=True' in log and '[Lift] single descent passed' in log
            assert '[Lift] before transfer ' in log
        print('PASS', path, 'one-way ride, higher transfer, stairs and demolition')
        return
    if '[Lift] bare routes passed' in log:
        assert log.count('road=False path=True')>=2 and '[Lift] no shaft destinations' in log
        assert '[Lift] finished=True' in log and '[Lift] saved' in log
        assert 'Plank up lane=0' in log and 'empty down lane=1' in log
        assert not re.search(r'(up lane=1|down lane=0)',log)
        assert 'unsupported=0 loadedTurns=0' in log and 'motionErrors=0' in log
        print('PASS', path, 'autonomous construction and cargo without upper paths')
        return
    assert '[Lift] routes passed' in log
    assert '[Lift] no shaft destinations' in log
    assert log.count('road=True path=True')>=9
    version = re.search(r'Paternoster \(Prototype\) \(v(\d+\.\d+\.\d+)\)',log)
    release = tuple(map(int,version[1].split('.'))) if version else (0,0,0)
    singles = release >= (0,3,3)
    rails = re.findall(r'\[Lift\] rail h=(\d+) lanes=(\d+) open=(True|False)',log)
    if '[Lift] build queued=' in log:
        assert '[Lift] build passed' in log
        if release >= (0,3,2):
            assert '[Lift] base unfinished without metal, supplied=10' in log
            assert '[Lift] metal consumed=10 remaining=0' in log
            print('PASS', path, '10 metal blocks for base and two extensions')
        assert rails == [(str(h),'2','True') for h in range(4)]
        pit = 'entryStairs=0' in log
        assert f'build queued={9 if pit else 12} entryStairs={0 if pit else 1}' in log
        parts = re.findall(r'\[Lift\] built (\S+)',log)
        assert [p for p in parts if p.startswith('Paternoster')] == [
            'PaternosterStart','Paternoster1','Paternoster1']
        assert sum(p.startswith('Platform.') for p in parts)==(6 if pit else 8)
        assert sum(p.startswith('Stairs.') for p in parts)==(0 if pit else 1)
        print('PASS', path, len(parts), 'constructed sites, 4 stops, 9 routes')
        return
    both='[Lift] both sides passed' in log
    if release >= (0,3,1):
        assert re.search(r'assembly rise=3 wheels=4 platforms=\d+ chains=2',log)
    if rails or (release >= (0,2,9) and '[Lift] reload' not in log):
        expected = [('0','2','True'), ('3','2','True')]
        if '[Lift] reload' not in log:
            staged = '[Lift] extended' in log
            expected[:0] = [('3','1',str(singles)), ('0','2',str(staged or singles))]
            if staged:
                expected[:0] = [('0','2','False'), ('1','2','False'), ('0','2','True'),
                                ('1','2','True'), ('2','2','False')]
                if both:
                    expected += [('2','2','True'), ('3','2','True')]
                    assert log.count('road=True path=True')>=48
                expected += [('1','1',str(singles)), ('2','2','True')]
                if both:
                    expected += [('2','1',str(singles))]
                expected += [('1','2','True')]
                if both:
                    expected += [('2','2','True')]
        assert rails == expected, rails
        print('PASS', path, len(rails), 'railing checks')
    if '[Lift] reload' not in log:
        assert '[Lift] stop checks passed' in log
        assert ('[Lift] single path and bare landing passed' if singles else '[Lift] isolated ') in log
        rush='[Lift] rush round=' in log
        if rush:
            result=next(line for line in log.splitlines() if '[Lift] rush result ' in line)
            totals={k:int(v) for k,v in re.findall(r'(\w+)=(\d+)',result)}
            assert totals['jumps']==0 and '[Lift] rush jump' not in log, result
            assert totals['sent']==totals['arrived'] and totals['sent']>=12, result
            assert totals['waits']>=totals['sent'] and totals['boarded']>=totals['sent'], result
            staged='[Lift] extended' in log
            rounds=3 if staged and 'maxLoad' in totals else 2
            assert totals['peak']>=2 and log.count('[Lift] rush round=')==rounds, result
            assert totals['verified']==totals['sent'] and totals['unassigned']==0, result
            assert totals['lateRefresh']>=1, result
            if 'boardJumps' in totals:
                assert totals['early']==totals['bypasses']==totals['boardJumps']==0, result
                assert totals['edgeChecks']==totals['sent'], result
            if 'maxLoad' in totals:
                assert totals['maxLoad']==4 and totals['full']>0, result
                assert totals['orderErrors']==totals['seatErrors']==0, result
                assert totals['sent']==9*rounds, result
                if staged:
                    assert totals['mixed']>0, result
                if both:
                    assert totals['bothSides']>0, result
            assert '[Lift] cabins ' in log, result
            print('PASS',result)
        else:
            assert '[Lift] finished=True' in log and '[Lift] saved' in log
            assert 'Plank up lane=0' in log and 'empty down lane=1' in log
        assert not re.search(r'(up lane=1|down lane=0)',log)
        if '[Lift] raised foundation' in log:
            assert re.findall(r'preview (\w+) .* allowed=(\w+)',log)==[
                ('Paternoster1','False'), ('PaternosterStart','True'),
                ('PaternosterStart','False'), ('Paternoster1','True')]
        if '[Lift] extended' in log:
            if '[Lift] pit foundation' in log:
                assert '[Lift] upper return isolated' in log
            assert '[Lift] construction isolated' in log and log.count('road=True path=True')>=16
            assert log.count('[Lift] isolated ')>=(1 if singles else 2)
        if '[Lift] remove upper path during ascent' in log:
            assert re.search(r'\[Lift\] interrupted rider .* on mesh=True',log)
        pause = re.search(r'longest stationary time in shafts=([0-9.,]+)',log)
        if pause:
            assert float(pause.group(1).replace(',','.'))<1.0
        if '[Lift] cabins ' in log:
            line=next(line for line in log.splitlines() if '[Lift] cabins ' in line)
            metrics={k:int(v) for k,v in re.findall(r'(\w+)=(\d+)',line)}
            assert metrics['unsupported']==metrics['loadedTurns']==0, line
            assert metrics.get('tilted',0)==0, line
            if 'pins' in metrics:
                assert metrics['pins']>0 and metrics['pinErrors']==0, line
                assert re.search(r'assembly rise=3 wheels=4 platforms=\d+ chains=2',log)
            if 'motionErrors' in metrics:
                assert metrics['motionErrors']==0 and metrics['waits']>=metrics['boarded']>0, line
            for key in (('down','exitBottom','over','under') if rush else ('up','down','exitTop','exitBottom','over','under')):
                assert metrics[key]>0, line
            print('PASS',line)
    print('PASS',path,log.count('road=True path=True'),'routes')


if __name__ == '__main__':
    if not __debug__:
        raise SystemExit('Run tests without -O')
    check_release()
    for path in sys.argv[1:]:
        check_run(path)
