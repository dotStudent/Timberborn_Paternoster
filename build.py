"""Build with the installed Roslyn compiler. No package restore or game writes."""
from pathlib import Path
import argparse
import json
import subprocess
import zipfile
import os
from assets import frame, icon, cabin, wheel, link, bearing

root = Path(__file__).resolve().parent
game = Path(os.environ.get('TIMBERBORN_DIR', r'C:\Program Files (x86)\Steam\steamapps\common\Timberborn'))
data = game / 'Timberborn_Data'
managed = data / 'Managed'
folder = 'Buildings/Paths/Paternoster/'
mods = Path.home() / 'Documents/Timberborn/Mods'
target = mods / 'Paternoster'


def compile_code(probe):
    sdk, directory = subprocess.check_output(['dotnet','--list-sdks'],text=True).splitlines()[-1].split(' [')
    compiler = Path(directory.rstrip(']')) / sdk / 'Roslyn/bincore/csc.dll'
    args = ['dotnet',str(compiler),'/nologo','/nostdlib','/target:library','/deterministic',
            '/optimize+', '/out:Paternoster.dll', '/pathmap:'+str(root)+'=src']
    libs = ['mscorlib','netstandard','System','System.Core','System.Collections.Immutable',
            'Bindito.Core','UnityEngine.CoreModule']
    refs = [managed/(name+'.dll') for name in libs]
    namespaces = 'BaseComponentSystem BlockSystem Common Navigation Coordinates SingletonSystem BlueprintSystem EntitySystem TemplateSystem Localization'
    namespaces += ' Characters CharacterModelSystem AssetSystem Timbermesh TimbermeshDTO LevelVisibilitySystem'
    namespaces += ' WalkingSystem CharacterMovementSystem TickSystem WorldPersistence'
    namespaces += ' TemplateInstantiation PathSystem BlockObjectModelSystem'
    namespaces += ' BuildingsNavigation BlockObjectAccesses MapStateSystem TerrainSystem'
    if probe:
        refs.append(managed/'UnityEngine.ImageConversionModule.dll')
        refs.append(managed/'UnityEngine.ScreenCaptureModule.dll')
        namespaces += ' CameraSystem GameDistricts StatusSystem SelectionSystem'
        namespaces += ' BehaviorSystem EnterableSystem'
        namespaces += ' ConstructionSites Carrying InventorySystem Goods SimpleOutputBuildings Buildings'
        namespaces += ' GameSceneLoading MapRepositorySystem GameSaveRuntimeSystem GameSaveRepositorySystem SettlementNameSystem TimeSystem GameStartup'
    refs.extend(managed/('Timberborn.'+name+'.dll') for name in namespaces.split())
    args.extend('/reference:'+str(path) for path in refs)
    subprocess.run(args + ['Paternoster.cs','Transfers.cs','Circuit.cs','Cabins.cs','Boarding.cs'] + (['/define:PROBE','Probe.cs'] if probe else []), cwd=root,check=True)
    return (root/'Paternoster.dll').read_bytes()


def main_blueprint(source, height):
    """Reserve bottom and top turn space once for a complete shaft."""
    spec = json.loads(source)
    del spec['PaternosterExtensionSpec']
    spec['TemplateSpec']['TemplateName'] = 'PaternosterStart'
    spec['PlaceableBlockObjectSpec']['ToolOrder'] = 34
    # Four return wheels and the first pair of chain runs.
    spec['BuildingSpec']['BuildingCost'] = [
        {'Id':'Log','Amount':8}, {'Id':'Plank','Amount':12}, {'Id':'MetalBlock','Amount':6}]
    spec['LabeledEntitySpec'].update(DisplayNameLocKey='Andi.Paternoster.Main',
                                     DescriptionLocKey='Andi.Paternoster.Access')
    block = spec['BlockObjectSpec']
    block['Size']['Z'] = height
    block['Blocks'] = [dict(cell, MatterBelow='Any' if z else 'GroundOrStackable',
                            Stackable='BlockObject' if z==height-1 else 'None')
                       for z in range(height) for cell in block['Blocks']]
    model = spec['Children']['#Finished']
    model['TimbermeshSpec']['Model'] = folder+'Start.Model'
    box = model['CollidersSpec']['BoxColliders'][0]
    box['Center']['Y'], box['Size']['Y'] = height/2, height
    return json.dumps(spec,indent=2).encode()


def build(probe):
    version = (data/'StreamingAssets/Version.txt').read_text(encoding='utf-8-sig').strip()
    print('Timberborn',version,flush=True)
    if version.split('-')[0] != '1.1.2.9':
        raise ValueError('Check the API and test against this version before updating the build.')
    files = {'Paternoster.dll':compile_code(probe), 'manifest.json':(root/'manifest.json').read_bytes()}
    files[folder+'Paternoster.blueprint.json'] = (root/'Paternoster.blueprint.json').read_bytes()
    height = 4
    files[folder+'PaternosterStart.blueprint.json'] = main_blueprint(files[folder+'Paternoster.blueprint.json'],height)
    files[folder+'Start.Model.timbermesh'] = frame(True,height)
    files[folder+'Cabin.Model.timbermesh'] = cabin()
    files[folder+'Wheel.Model.timbermesh'] = wheel()
    files[folder+'Link.Model.timbermesh'] = link()
    files[folder+'Bearing.Model.timbermesh'] = bearing()
    for faction in ('Folktails','IronTeeth'):
        key = 'Buildings.'+faction
        collection = {'TemplateCollectionSpec':{'CollectionId':key,
                      'Blueprints#append':[folder+'PaternosterStart.blueprint',folder+'Paternoster.blueprint']}}
        files['TemplateCollections/TemplateCollection.'+key+'.blueprint.json'] = json.dumps(collection).encode()
    for locale in ('deDE','enUS'):
        name = locale+'_Paternoster.csv'
        files['Localizations/'+name] = (root/name).read_bytes()
    files[folder+'Frame.Model.timbermesh'] = frame(True)
    files[folder+'Base.Model.timbermesh'] = frame(False)
    files[folder+'PaternosterIcon.png'] = icon()
    files[folder+'PaternosterIcon.png.meta.json'] = b'{"isSprite":true}'
    for name, payload in files.items():
        if name.endswith('.json'):
            json.loads(payload)
    return files


def install(files):
    if not mods.is_dir() or target.resolve() != mods.resolve()/'Paternoster':
        raise ValueError('Check your Timberborn Mods directory')
    if target.exists() and any(target.iterdir()):
        old = json.loads((target/'manifest.json').read_bytes())
        if old['Id'] != json.loads(files['manifest.json'])['Id']:
            raise ValueError('Different mod in target folder')
    for name in files:
        dest = target / name
        if not dest.resolve().is_relative_to(target.resolve()) or dest.is_symlink():
            raise ValueError(dest)
    for name in sorted(files, key=lambda x:x=='manifest.json'):
        dest = target / name
        if dest.is_file() and dest.read_bytes() == files[name]:
            continue
        dest.parent.mkdir(parents=True,exist_ok=True)
        temp = dest.with_name(dest.name+'.new')
        with temp.open('xb') as f:
            f.write(files[name])
        temp.replace(dest)
        assert dest.read_bytes() == files[name]
    print('Installed and verified',target)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--install', action='store_true')
    parser.add_argument('--probe', action='store_true',help='Include test-only game driver')
    args = parser.parse_args()
    files = build(args.probe)
    name = 'Paternoster-Probe.zip' if args.probe else 'Paternoster.zip'
    with zipfile.ZipFile(root/name,'w') as archive:
        for path, content in sorted(files.items()):
            archive.writestr(zipfile.ZipInfo('Paternoster/'+path),content,compress_type=zipfile.ZIP_DEFLATED)
    print(name,len(files),'files')
    if args.install:
        install(files)
