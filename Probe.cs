// Compiled only by build.py --probe. Never operate on a normal settlement.
using System;
using System.Collections.Generic;
using System.Linq;
using Bindito.Core;
using Timberborn.BlockSystem;
using Timberborn.BuildingsNavigation;
using Timberborn.BehaviorSystem;
using Timberborn.CharacterMovementSystem;
using Timberborn.EnterableSystem;
using Timberborn.WalkingSystem;
using Timberborn.Carrying;
using Timberborn.CharacterModelSystem;
using Timberborn.CameraSystem;
using Timberborn.GameDistricts;
using Timberborn.StatusSystem;
using Timberborn.SelectionSystem;
using Timberborn.ConstructionSites;
using Timberborn.Coordinates;
using Timberborn.EntitySystem;
using Timberborn.GameSaveRepositorySystem;
using Timberborn.GameSaveRuntimeSystem;
using Timberborn.GameSceneLoading;
using Timberborn.Goods;
using Timberborn.MapRepositorySystem;
using Timberborn.Navigation;
using Timberborn.PathSystem;
using Timberborn.SettlementNameSystem;
using Timberborn.SimpleOutputBuildings;
using Timberborn.SingletonSystem;
using Timberborn.TemplateSystem;
using Timberborn.TerrainSystem;
using Timberborn.TimeSystem;
using UnityEngine;
using V = UnityEngine.Vector3Int;

namespace Andi.Paternoster.Tests
{
    [Context("MainMenu")]
    public sealed class StartConfig : Configurator
    {
        public static bool Enabled => Environment.GetCommandLineArgs().Contains("-paternosterTest");
        public static bool Staged => Environment.GetCommandLineArgs().Contains("-stagedLift");
        public static string Faction => Staged ? "IronTeeth" : "Folktails";
        public static string Name => "PaternosterTest" + System.Diagnostics.Process.GetCurrentProcess().Id;
        protected override void Configure()
        {
            if (Enabled && !Environment.GetCommandLineArgs().Contains("-saveName"))
                Bind<Start>().AsSingleton();
        }
    }

    public sealed class Start : IUpdatableSingleton
    {
        private readonly GameSceneLoader scenes;
        private readonly MapRepository maps;
        private int frame;
        public Start(GameSceneLoader scenes, MapRepository maps)
        {
            this.scenes = scenes;
            this.maps = maps;
        }

        public void UpdateSingleton()
        {
            if (++frame != 90) return;
            var names = maps.GetBuiltinMapNames().ToList();
            var map = names.FirstOrDefault(n => n.StartsWith("Plains")) ?? names.First();
            Debug.Log("[Lift] starting " + map + " " + StartConfig.Name);
            scenes.StartNewGameInstantly(StartConfig.Faction,MapFileReference.FromResource(map),StartConfig.Name);
        }
    }

    [Context("Game")]
    public sealed class TestConfig : Configurator
    {
        protected override void Configure()
        {
            if (StartConfig.Enabled) Bind<Probe>().AsSingleton();
        }
    }

    public sealed class Probe : IUpdatableSingleton
    {
        private readonly TemplateService templates;
        private readonly ConstructionFactory factory;
        private readonly IBlockService blocks;
        private readonly ITerrainService terrain;
        private readonly EntityRegistry entities;
        private readonly INavigationService nav;
        private readonly INavMeshService mesh;
        private readonly SettlementReferenceService settlement;
        private readonly GameSaver saver;
        private readonly SpeedManager speed;
        private readonly GameLoader loader;
        private readonly BlockValidator validator;
        private readonly BlockObjectFactory previews;
        private readonly LiftAnimation animation;
        private readonly IConnectionService connections;
        private readonly bool railView=Environment.GetCommandLineArgs().Contains("-railView");
        private readonly bool buildLift=Environment.GetCommandLineArgs().Contains("-buildLift");
        private readonly bool triple=Environment.GetCommandLineArgs().Contains("-tripleLift");
        private readonly bool deck=Environment.GetCommandLineArgs().Contains("-largeDeck");
        private readonly bool redirect=Environment.GetCommandLineArgs().Contains("-redirectLift");
        private readonly bool repeatRedirect=Environment.GetCommandLineArgs().Contains("-repeatRedirect");
        private readonly bool dense=Environment.GetCommandLineArgs().Contains("-manyStops");
        private readonly bool warehouse=Environment.GetCommandLineArgs().Contains("-warehouse");
        private const int DeckRise=12;
        private string OrderTemplate => deck?(warehouse?"LargeWarehouse.":"LargePile.")+StartConfig.Faction:"Triple"+Platform;
        private int initialLogs, initialPlanks;
        private readonly IDistrictService districts;
        private readonly bool rearBuild=Environment.GetCommandLineArgs().Contains("-rearBuild");
        private readonly bool both=Environment.GetCommandLineArgs().Contains("-bothLift");
        private readonly bool cross=Environment.GetCommandLineArgs().Contains("-crossLift");
        private readonly bool single=Environment.GetCommandLineArgs().Contains("-singleLift");
        private readonly bool stranded=Environment.GetCommandLineArgs().Contains("-strandedLift");
        private readonly bool high=Environment.GetCommandLineArgs().Contains("-highLanding");
        private readonly bool tall=Environment.GetCommandLineArgs().Contains("-tallLift");
        private int SingleRise => tall?DeckRise:high?2:1;
        private readonly bool above=Environment.GetCommandLineArgs().Contains("-aboveLanding");
        private readonly bool rescue=Environment.GetCommandLineArgs().Contains("-rescueLift");
        private readonly bool sendTwo=Environment.GetCommandLineArgs().Contains("-sendTwo");
        private readonly List<GoodCarrier> testRiders=new List<GoodCarrier>();
        private int dispatched, released;
        private readonly CameraService gameCamera;
        private readonly EntitySelectionService selection;
        private readonly bool bare=Environment.GetCommandLineArgs().Contains("-bareLift");
        private Walker passenger;
        private BlockObject singlePath,singleFloor,singleExtension;
        private int reached;
        private int transferBoards;
        private bool visitedHigher;
        private V UpperSide => cross?-Y:Y;
        private readonly List<BlockObject> work=new List<BlockObject>();
        private int builtAt;
        private readonly PositionDestinationFactory destinations;
        private readonly bool rush=Environment.GetCommandLineArgs().Contains("-rushLift");
        private readonly EntityService entityService;
        private readonly Dictionary<GoodCarrier,Vector3> previous = new Dictionary<GoodCarrier,Vector3>();
        private int maxRiders;
        private readonly bool capture=Environment.GetCommandLineArgs().Contains("-liftView");
        private readonly bool movie=Environment.GetCommandLineArgs().Contains("-chainMovie");
        private readonly bool lowerTurn=Environment.GetCommandLineArgs().Contains("-lowerTurn");
        private readonly bool followTurn=Environment.GetCommandLineArgs().Contains("-followTurn");
        private int FirstFrame => followTurn?650:560;
        private string moviePath;
        private bool sideView, downView;
        private bool legacy;
        private readonly bool interrupt = Environment.GetCommandLineArgs().Contains("-interruptLift");
        private int interruptedAt;
        private GoodCarrier interruptedRider;
        private readonly Dictionary<GoodCarrier,float> stillSince = new Dictionary<GoodCarrier,float>();
        private float longestPause;
        private readonly List<GoodCarrier> carriers = new List<GoodCarrier>();
        private readonly HashSet<string> observations = new HashSet<string>();
        private int frame;
        private V origin, door;
        private BlockObject site, first;
        private string Platform => "Platform."+StartConfig.Faction;
        private static readonly V X = new V(1,0,0), Y = new V(0,1,0), Z = new V(0,0,1);
        private const int Height = 3;

        public Probe(TemplateService templates, ConstructionFactory factory, IBlockService blocks,
                     ITerrainService terrain, EntityRegistry entities, INavigationService nav,
                     SettlementReferenceService settlement, GameSaver saver, SpeedManager speed,
                     GameLoader loader, BlockValidator validator, EntityService entityService, INavMeshService mesh,
                     BlockObjectFactory previews, LiftAnimation animation, PositionDestinationFactory destinations,
                     IConnectionService connections, CameraService gameCamera, EntitySelectionService selection,
                     IDistrictService districts)
        {
            this.templates=templates; this.factory=factory; this.blocks=blocks;
            this.terrain=terrain; this.entities=entities; this.nav=nav;
            this.settlement=settlement; this.saver=saver; this.speed=speed; this.loader=loader;
            this.validator=validator;
            this.previews=previews;
            this.animation=animation;
            this.connections=connections;
            this.districts=districts;
            this.gameCamera=gameCamera;
            this.selection=selection;
            this.destinations=destinations;
            this.entityService=entityService;
            this.mesh=mesh;
        }

        private static void Log(string text) => Debug.Log("[Lift] " + text);

        private void View()
        {
            var args=Environment.GetCommandLineArgs();
            int index=Array.IndexOf(args,"-logFile");
            if (index<0 || index+1>=args.Length) return;
            bool filming=movie && frame>=FirstFrame && frame<FirstFrame+180;
            var output=System.IO.Path.ChangeExtension(args[index+1],"lift"+frame+".png");
            var cameraObject=new GameObject("Paternoster test view");
            var camera=cameraObject.AddComponent<Camera>();
            var texture=new RenderTexture(860,1040,24);
            var picture=new Texture2D(860,1040,TextureFormat.RGB24,false);
            var previous=RenderTexture.active;
            try
            {
                camera.enabled=false;
                camera.orthographic=true;
                camera.orthographicSize=3.85f;
                camera.targetTexture=texture;
                var target=NavigationCoordinateSystem.GridToWorld(origin)+new Vector3(.5f,2,0);
                camera.transform.position=target+new Vector3(downView?8:-8,2,-5);
                if (railView)
                {
                    camera.orthographicSize=2.15f;
                    target=NavigationCoordinateSystem.GridToWorld(origin+Height*Z)+new Vector3(.5f,.14f,cross?-.6f:.6f);
                    camera.transform.position=target+new Vector3(3,cross?5:8,cross?-7:7);
                }
                if (filming)
                {
                    bool detail=frame<644;
                    camera.orthographicSize=detail?1.92f:3.58f;
                    target=NavigationCoordinateSystem.GridToWorld(origin)+new Vector3(.5f,detail?3.48f:1.85f,0);
                    camera.transform.position=target+(detail?new Vector3(-3.2f,3.8f,-8):new Vector3(4.5f,2.4f,-9));
                    if (lowerTurn || followTurn)
                    {
                        // Keep the entire lower arc in view, including the space below the landing.
                        float angle=followTurn?.51f:Mathf.Lerp(-.48f,.47f,Mathf.SmoothStep(0,1,(frame-560)/179f));
                        camera.orthographicSize=1.56f;
                        target=NavigationCoordinateSystem.GridToWorld(origin)+new Vector3(.5f,.19f,0);
                        camera.transform.position=target+new Vector3(2.6f*Mathf.Sin(angle),.9f,-2.6f*Mathf.Cos(angle));
                    }
                    if (moviePath==null)
                        moviePath=System.IO.Path.ChangeExtension(args[index+1],"lift.mjpg");
                }
                camera.transform.LookAt(target);
                camera.Render();
                RenderTexture.active=texture;
                picture.ReadPixels(new Rect(0,0,860,1040),0,0);
                picture.Apply();
                using (var file=System.IO.File.Open(filming?moviePath:output,
                    filming && frame>FirstFrame?System.IO.FileMode.Append:System.IO.FileMode.CreateNew,
                    System.IO.FileAccess.Write))
                {
                    var bytes=filming?picture.EncodeToJPG(95):picture.EncodeToPNG();
                    file.Write(bytes,0,bytes.Length);
                }
                if (!filming || frame==FirstFrame || frame==FirstFrame+179) Log("view "+frame+" time="+Time.timeAsDouble);
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=previous;
                texture.Release();
                UnityEngine.Object.Destroy(texture);
                UnityEngine.Object.Destroy(picture);
                UnityEngine.Object.Destroy(cameraObject);
            }
        }

        private void Preview(string name, V p, bool expected)
        {
            var spec=templates.GetAll<TemplateSpec>().Single(s=>s.TemplateName==name).GetSpec<BlockObjectSpec>();
            var obj=previews.CreateAsPreview(spec,null,new Placement(p));
            try
            {
                if (obj.IsValid()!=expected) throw new Exception("Unexpected preview "+name+" "+p);
                Log("preview "+name+" "+p+" allowed="+expected);
            }
            finally { UnityEngine.Object.Destroy(obj.GameObject); }
        }

        private BlockObject Place(string name, V p, bool finished = true)
        {
            var template = templates.GetAll<TemplateSpec>().Single(s => s.TemplateName == name);
            bool rotate=rearBuild && (name==LiftPlacement.Main || name==LiftPlacement.Extension);
            var placement=rotate?new Placement(p+X,Orientation.Cw180,FlipMode.Unflipped):new Placement(p);
            if (!validator.BlocksValid(template.GetSpec<BlockObjectSpec>(),placement))
                throw new Exception("Invalid placement "+name+" "+p);
            var setup = new EntitySetup.Builder(template.Blueprint);
            return finished ? factory.CreateAsFinished(setup,placement)
                            : factory.CreateAsUnfinished(setup,placement);
        }

        private bool Clear(V p)
        {
            if (!terrain.OnGround(p)) return false;
            for (int z=0;z<=(deck || tall?DeckRise+3:Height+2);z++)
                if (blocks.AnyObjectAt(p+z*Z) || terrain.Underground(p+z*Z)) return false;
            return true;
        }

        // Find an empty two-wide strip on the district's plateau, with a
        // path leading to the lower landing under the elevated platform.
        private void Setup()
        {
            BlockObject center = null;
            foreach (var e in entities.Entities)
            {
                if (e.TryGetComponent<GoodCarrier>(out var carrier)) carriers.Add(carrier);
                if (e.TryGetComponent<TemplateSpec>(out var spec) && spec.TemplateName.StartsWith("DistrictCenter."))
                    center = e.GetComponent<BlockObject>();
            }
            if (center == null) throw new Exception("District center missing");
            door = center.PositionedEntrance.DoorstepCoordinates;
            Log("door " + door + " carriers " + carriers.Count);
            var queue = new Queue<V>();
            var prev = new Dictionary<V,V> { [door]=door };
            queue.Enqueue(door);
            while (queue.Count>0)
            {
                var p = queue.Dequeue();
                var a = triple?p+2*Y:p-(StartConfig.Staged?2:3)*Y;
                var area = new HashSet<V>{a,a+X,a+Y,a+X+Y,a+2*X+Y,a+3*X+Y};
                if (both || cross) for(int i=0;i<4;i++) area.Add(a-Y+i*X);
                if (triple) { area.Add(a-Y); area.Add(a-Y+X); }
                if (deck)
                    for(int i=-2;i<=2;i++)
                        for(int j=1;j<=5;j++) area.Add(a+i*X+j*Y);
                if (single)
                {
                    area.Add(a-Y); area.Add(a-Y+X); area.Add(a+Y-X);
                    area.Add(a+Y-2*X); area.Add(a+2*Y-X); area.Add(a+2*Y-2*X);
                    area.Add(a+3*Y-X); area.Add(a+3*Y-2*X);
                }
                if (!StartConfig.Staged) area.Add(a+2*Y);
                bool free = area.All(Clear) && Clear(p) && !area.Contains(door) &&
                            (!(stranded || triple) || (door-p).sqrMagnitude>=25);
                for (var q=p; free && q!=door; q=prev[q]) free=!area.Contains(q);
                if (free)
                {
                    origin=a;
                    for (var q=p; q!=door; q=prev[q]) Place("Path",q);
                    if (blocks.GetPathObjectAt(door)==null) Place("Path",door);
                    break;
                }
                foreach (var v in new[]{X,-X,Y,-Y})
                {
                    var q = p+v;
                    if (!prev.ContainsKey(q) && (q-door).sqrMagnitude<225 && Clear(q))
                    { prev[q]=p; queue.Enqueue(q); }
                }
            }
            if (origin==V.zero) throw new Exception("No test strip");
            // Stop autonomous journeys before placing the test tower. Moving
            // an existing passenger to the start would invalidate this test.
            if (rush || (redirect && deck && triple))
                foreach(var c in entities.Entities)
                {
                    if (!c.TryGetComponent<Walker>(out var w) ||
                        !c.TryGetComponent<BehaviorManager>(out var behavior)) continue;
                    behavior.DisableComponent();
                    w.StopNextTick();
                }
            if (triple)
            {
                terrain.UnsetTerrain(origin-Z,1);
                terrain.UnsetTerrain(origin+X-Z,1);
                Place(LiftPlacement.Main,origin-Z);
                for(int h=3;h<=(deck?DeckRise+1:8);h++) Place(LiftPlacement.Extension,origin+h*Z);
                for(int i=0;i<2;i++)
                {
                    var p=origin+Y+i*X;
                    Place("Path",origin-Y+i*X);
                    if (deck)
                    {
                        if (dense)
                            for(int h=0;h<DeckRise-1;h++) Place(Platform,p+h*Z);
                        continue;
                    }
                    Place("Triple"+Platform,p);
                    Place("Path",p+3*Z);
                    Place("Triple"+Platform,p+3*Z);
                }
                buildSupply=center.GetComponent<SimpleOutputInventory>();
                if (deck)
                {
                    var support=origin+3*Y;
                    for(int h=0;h<9;h+=3) Place("Triple"+Platform,support+h*Z);
                    Place("Double"+Platform,support+9*Z);
                    Place("MetalPlatform5x5."+StartConfig.Faction,origin-2*X+Y+(DeckRise-1)*Z);
                    var supplies=buildSupply.Inventory;
                    foreach(var id in new[]{"Log","Plank"})
                        supplies.GiveExistingIgnoringCapacity(new GoodAmount(id,90));
                    supplies.GiveExistingIgnoringCapacity(new GoodAmount("Water",150));
                    initialLogs=supplies.AmountInStock("Log");
                    initialPlanks=supplies.AmountInStock("Plank");
                    gameCamera.MoveTargetTo(NavigationCoordinateSystem.GridToWorld(support+(DeckRise-2)*Z));
                    gameCamera.HorizontalAngle=36f;
                    gameCamera.VerticalAngle=30f;
                    gameCamera.SetZoomLevel(20f,0f);
                    speed.ChangeSpeed(7f);
                    Log("deck base="+origin+" rise="+DeckRise+" dense="+dense);
                    return;
                }
                buildSupply.Inventory.GiveExistingIgnoringCapacity(new GoodAmount("Plank",24));
                gameCamera.MoveTargetTo(NavigationCoordinateSystem.GridToWorld(origin+Y+5*Z)+new Vector3(.35f,.2f,-.35f));
                gameCamera.HorizontalAngle=150f;
                gameCamera.VerticalAngle=26f;
                gameCamera.SetZoomLevel(16f,0f);
                speed.ChangeSpeed(3f);
                Log("triple base="+origin);
                return;
            }
            if (buildLift)
            {
                SetupBuild(center);
                return;
            }
            if (StartConfig.Staged)
            {
                if (origin.z<2) throw new Exception("Test pit too shallow");
                terrain.UnsetTerrain(origin-Z,1);
                terrain.UnsetTerrain(origin+X-Z,1);
                first=Place(LiftPlacement.Main,origin-Z,false);
            }
            else
            {
                Preview(LiftPlacement.Extension,origin,false);
                Preview(LiftPlacement.Main,origin,true);
                Place(LiftPlacement.Main,origin);
                Preview(LiftPlacement.Main,origin+4*Z,false);
                Preview(LiftPlacement.Extension,origin+4*Z,true);
                Place("Stairs."+StartConfig.Faction,origin+2*Y);
                for(int i=0;i<(stranded?2:4);i++) Place(Platform,origin+Y+i*X);
                origin+=Z;
            }
            Log((StartConfig.Staged?"pit":"raised")+" foundation "+(origin-Z)+" first stop "+origin);
            for (int i=0;i<2;i++) Place("Path",origin+Y+i*X);
            if (stranded)
            {
                for(int h=3;h<=SingleRise+1;h++) Place(LiftPlacement.Extension,origin+h*Z);
                if (tall)
                    for(int h=0;h<SingleRise;h+=3) Place("Triple"+Platform,origin+Y+h*Z);
                else Place(high?"Double"+Platform:Platform,origin+Y);
                if (above) Place(Platform,origin+Y+SingleRise*Z);
                var supply=center.GetComponent<SimpleOutputInventory>().Inventory;
                foreach(string id in new[]{"Log","Plank"})
                    supply.GiveExistingIgnoringCapacity(new GoodAmount(id,12));
                gameCamera.MoveTargetTo(NavigationCoordinateSystem.GridToWorld(origin+Y+SingleRise*Z)+new Vector3(.35f,.2f,-.35f));
                gameCamera.HorizontalAngle=135f;
                gameCamera.VerticalAngle=18f;
                gameCamera.SetZoomLevel(9.4f,0f);
                if (above)
                {
                    gameCamera.HorizontalAngle=161f;
                    gameCamera.VerticalAngle=12f;
                    gameCamera.SetZoomLevel(8.4f,0f);
                }
                speed.ChangeSpeed(3f);
                return;
            }
            if (single)
            {
                Place(Platform,origin+Y-X-Z);
                Place(Platform,origin+Y-2*X-Z);
                singleFloor=Place(Platform,origin+Y);
                singlePath=Place("Path",origin+Y+Z);
                speed.ChangeSpeed(2f);
                return;
            }
            for (int h=0;h<Height;h++)
            {
                if (!StartConfig.Staged && h>0) Place(LiftPlacement.Extension,origin+(h+2)*Z);
                if (StartConfig.Staged && h>0)
                    for(int i=0;i<2;i++) Place("Path",origin+Y+i*X+h*Z);
                for (int i=0;i<4;i++) Place(Platform,origin+Y+i*X+h*Z);
            }
            if (both || cross)
                for(int h=StartConfig.Staged?0:-1;h<Height;h++)
                    for(int i=0;i<4;i++) Place(Platform,origin-Y+i*X+h*Z);
            if (!bare) Place("Path",origin+UpperSide+Height*Z);
            var inv = center.GetComponent<SimpleOutputInventory>().Inventory;
            inv.GiveExistingIgnoringCapacity(new GoodAmount("Plank",12));
            // Builders can work from one floor below. In the staged test
            // raise the work itself so a lower intermediate stop won't do.
            if (!bare) Place("Path",origin+UpperSide+2*X+Height*Z);
            var target=origin+UpperSide+3*X+Height*Z;
            if (StartConfig.Staged)
            {
                Place(Platform,target);
                target+=Z;
            }
            site=Place(Platform,target,rush);
            Log("site " + site.Coordinates);
        }

        private SimpleOutputInventory buildSupply;
        private int metalAtStart;

        private void SetupBuild(BlockObject center)
        {
            buildSupply=center.GetComponent<SimpleOutputInventory>();
            var inv=buildSupply.Inventory;
            foreach (var id in new[]{"Log","Plank"})
                inv.GiveExistingIgnoringCapacity(new GoodAmount(id,90));
            metalAtStart=inv.AmountInStock("MetalBlock");
            if (metalAtStart!=0) throw new Exception("Expected no initial metal");
            if (StartConfig.Staged)
            {
                terrain.UnsetTerrain(origin-Z,1);
                terrain.UnsetTerrain(origin+X-Z,1);
                for(int lane=0;lane<2;lane++) Place("Path",origin+Y+lane*X);
            }
            else
            {
                work.Add(Place("Stairs."+StartConfig.Faction,origin+2*Y,false));
                origin+=Z;
            }
            first=Place(LiftPlacement.Main,origin-Z,false);
            work.Add(first);
            if (rearBuild)
            {
                if (first.TransformCoordinates(-Y)!=origin-Z+X+Y) throw new Exception("Rear setup mismatch");
                Log("rear build rotated");
            }
            for (int h=1;h<Height;h++)
                work.Add(Place(LiftPlacement.Extension,origin+(h+2)*Z,false));
            for (int h=StartConfig.Staged?0:-1;h<Height;h++)
                for (int lane=0;lane<2;lane++)
                    work.Add(Place(Platform,origin+Y+lane*X+h*Z,false));
            if (work.Any(o=>o.IsFinished)) throw new Exception("Expected unfinished sites");
            Log("build queued="+work.Count+" entryStairs="+(StartConfig.Staged?0:1)+" origin="+origin);
            speed.ChangeSpeed(7f);
        }

        private void CheckBuild()
        {
            if (frame%25!=0) return;
            if (frame==450)
            {
                if (first.IsFinished) throw new Exception("Base built without metal");
                var inv=buildSupply.Inventory;
                inv.GiveExistingIgnoringCapacity(new GoodAmount("MetalBlock",10));
                Log("base unfinished without metal, supplied="+inv.AmountInStock("MetalBlock"));
            }
            foreach (var obj in work.Where(o=>o.IsFinished).ToList())
            {
                var name=obj.GetComponent<TemplateSpec>().TemplateName;
                Log("built "+name+" "+obj.Coordinates);
                if (name==Platform) Place("Path",obj.Coordinates+Z);
                work.Remove(obj);
            }
            if (frame%600==0)
                foreach (var o in work)
                {
                    var c=o.GetComponent<ConstructionSite>();
                    var accesses=o.GetComponent<ConstructionSiteAccessible>().Accessible.Accesses;
                    Log("remaining "+o.Coordinates+" material="+c.MaterialProgress+" on="+c.IsOn+
                        " access="+string.Join(" ",accesses.Select(NavigationCoordinateSystem.WorldToGridInt)));
                }
            if (frame>7500) throw new Exception("Construction timed out");
            if (work.Count!=0) return;
            if (builtAt==0) builtAt=frame;
            if (frame<builtAt+50) return;
            var remaining=buildSupply.Inventory.AmountInStock("MetalBlock");
            if (remaining!=metalAtStart) throw new Exception("Unexpected remaining metal "+remaining);
            Log("metal consumed=10 remaining="+remaining);
            for (int h=0;h<=Height;h++) Rail(h,true);
            CheckShafts();
            for(int i=0;i<2;i++)
                for(int j=0;j<2;j++)
                {
                    var a=origin+Y+i*X; var b=origin+Y+Height*Z+j*X;
                    Check(a,b); Check(b,a);
                }
            var start=NavigationCoordinateSystem.GridToWorld(door);
            var end=NavigationCoordinateSystem.GridToWorld(origin+Y+Height*Z);
            if (!nav.FindInstantRoadPath(start,end,out _) ||
                !nav.FindPathUnlimitedRange(start,end,new List<PathCorner>(),out _))
                throw new Exception("District route missing after construction");
            Log("district road=True path=True");
            Log("routes passed");
            Log("build passed frame="+frame);
            Application.Quit();
        }

        private void Check(V a,V b,bool requireRoad=true)
        {
            var s=NavigationCoordinateSystem.GridToWorld(a);
            var t=NavigationCoordinateSystem.GridToWorld(b);
            var corners=new List<PathCorner>();
            bool road=nav.FindInstantRoadPath(s,t,out _);
            bool path=nav.FindPathUnlimitedRange(s,t,corners,out float distance);
            Log(a+" to "+b+" road="+road+" path="+path+" distance="+distance+
                " corners="+string.Join(" ",corners.Select(c=>c.Position.ToString()+"#"+c.GroupId)));
            if ((requireRoad && !road) || !path)
            {
                for(int h=0;h<Height;h++)
                {
                    var c=origin+Y+h*Z;
                    Log("links "+c+" horizontal="+mesh.AreConnected(c,c+X)
                        +" regular="+mesh.AreConnected(c,c+X+Z)+" instant="+mesh.AreConnectedInstant(c,c+X+Z)
                        +" road="+mesh.AreConnectedRoadInstant(c,c+X+Z));
                }
                throw new Exception("Missing route, reachable "+nav.DestinationIsReachableUnlimitedRange(s,t)
                    +" start "+nav.IsOnNavMesh(s)+" end "+nav.IsOnNavMesh(t));
            }
            int vertical = 0;
            for (int i=1;i<corners.Count;i++)
            {
                var p=corners[i-1].Position;
                var q=corners[i].Position;
                if (p.y==q.y)
                {
                    if ((p.z==origin.y+.5f || q.z==origin.y+.5f) && p.x!=q.x)
                        throw new Exception("Direct shaft change");
                    if (p.y>s.y && p.y<t.y || p.y>t.y && p.y<s.y)
                        throw new Exception("Intermediate lane switch");
                    continue;
                }
                if (p.x!=q.x || p.z!=q.z || p.z!=origin.y+.5f ||
                    p.x!=origin.x+((s.y<t.y)!=rearBuild?.5f:1.5f))
                    throw new Exception("Incorrect shaft");
                if (i<2 || i+1>=corners.Count || corners[i-2].Position.z!=s.z ||
                    corners[i+1].Position.z!=t.z)
                    throw new Exception("Incorrect boarding or alighting side");
                vertical++;
            }
            if (vertical!=1) throw new Exception("Expected one continuous ride");
        }

        private void Disconnected(V a,V b)
        {
            var s=NavigationCoordinateSystem.GridToWorld(a);
            var t=NavigationCoordinateSystem.GridToWorld(b);
            if (nav.FindInstantRoadPath(s,t,out _) || nav.FindInstantRoadPath(t,s,out _) ||
                nav.FindPathUnlimitedRange(s,t,new List<PathCorner>(),out _) ||
                nav.FindPathUnlimitedRange(t,s,new List<PathCorner>(),out _))
                throw new Exception("Incomplete stop connected "+a+" "+b);
            Log("isolated "+a+" "+b);
        }

        private sealed class Descent
        {
            public Walker Walker;
            public CharacterModel Model;
            public Vector3 Previous;
            public bool Seen,Arrived,Replanned,Waited,AtEdge,Rear,Refreshed;
            public double Due;
            public int From,To;
            public CabinBookings.Ticket Ticket;
        }

        private readonly List<Descent> group=new List<Descent>();
        private int drops,peakDown,arrivals,departures,round,waitsAtStart,boardsAtStart,verified,lateRefresh,unassigned;
        private double previousFrame;
        private int earlyEntries,closeWaiters,bypasses,edgeChecks,boardJumps;
        private int maxLoad,seatErrors,mixed,fullFrames,orderErrors,bothSides;

        private void SendGroup()
        {
            group.Clear();
            round++;
            var top=NavigationCoordinateSystem.GridToWorld(origin+Y+X+Height*Z);
            foreach(var c in carriers)
            {
                if (!c.TryGetComponent<Walker>(out var walker)) continue;
                var model=c.GetComponent<CharacterModel>();
                int index=group.Count;
                // Only in a fresh, disposable test settlement. Give the
                // walkers simultaneous real destinations without AI orders.
                var enterer=c.GetComponent<Enterer>();
                if (enterer.IsInside) enterer.Exit();
                int from=round==3 && index>=4?Height-1:Height;
                int to=round==3 && index==3?Height-1:0;
                bool rear=both && index%2!=0;
                c.Transform.position=top+new Vector3(round==3 || both?0:index%3-1,from-Height,(index/3-1)*.14f-(rear?2:0));
                c.GetComponent<MovementAnimator>().StopAnimatingMovement();
                var goal=NavigationCoordinateSystem.GridToWorld(origin+Y+(index%2)*X+to*Z);
                walker.GoTo(destinations.Create(goal,0));
                if (!walker.CurrentDestinationReachable) throw new Exception("Unreachable rush destination");
                group.Add(new Descent{Walker=walker, Model=model, Previous=model.Position,From=from,To=to,Rear=rear});
            }
            departures+=group.Count;
            previousFrame=Time.timeAsDouble;
            Log("rush round="+round+" count="+group.Count);
        }

        private void Rush()
        {
            if (frame==560)
            {
                if (carriers.Any(c=>animation.ObservedGate.ContainsKey(c.GetComponent<CharacterModel>())))
                    throw new Exception("Passenger already on lift before rush test");
                waitsAtStart=animation.Waits;
                boardsAtStart=animation.Boarded;
                SendGroup();
                return;
            }
            int moving=0;
            var now=animation.SampleTime;
            for(int i=0;i<group.Count;i++)
            {
                var r=group[i];
                if (r.Arrived || !animation.Observed.TryGetValue(r.Model,out var p)) continue;
                var delta=r.Previous.y-p.y;
                float height=p.y-origin.z;
                bool ticket=animation.ObservedGate.TryGetValue(r.Model,out var gate) &&
                    gate.Start.y==origin.z+r.From && gate.End.y==origin.z+r.To;
                if (ticket && now>=gate.Due && previousFrame<gate.Due+.08 &&
                    (p-r.Previous).magnitude>3.6*(now-previousFrame)+.03) boardJumps++;
                float Depth(Vector3 v) => (v.z-origin.y-.5f)*(r.Rear?-1:1);
                if (ticket && now<gate.Due && height==r.From && Depth(p)>=.5f)
                {
                    if (!r.Waited) verified++;
                    if (r.Ticket!=null && r.Ticket!=gate.Ticket) orderErrors++;
                    r.Ticket=gate.Ticket;
                    r.Waited=true;
                    r.Due=gate.Due;
                    if (Math.Abs(p.x-origin.x-1.5f)<.24f && Depth(p)<.73f)
                    {
                        if (!r.AtEdge) edgeChecks++;
                        r.AtEdge=true;
                        foreach(var other in group)
                        {
                            if (other==r || other.Rear!=r.Rear || other.From!=r.From || !other.Waited || other.Seen ||
                                !animation.Observed.TryGetValue(other.Model,out var q)) continue;
                            if ((q-p).sqrMagnitude<.04f) closeWaiters++;
                            if (other.AtEdge && other.Due>gate.Due+.01 &&
                                Depth(other.Previous)<.73f && !r.Seen && Depth(r.Previous)>=.73f)
                                bypasses++;
                        }
                    }
                }
                if (ticket && now<gate.Due && (height<r.From-.01f || Depth(p)<.5f)) earlyEntries++;
                if (Math.Abs(delta)>Circuit.Speed*(now-previousFrame)+.015)
                {
                    if (++drops<=10) Log("rush jump round="+round+" person="+i+" t="+now+
                        " from="+r.Previous.ToString("F4")+" to="+p.ToString("F4")+" logical="+r.Walker.Transform.position);
                }
                if (height>r.To+.01f && height<r.From-.01f)
                {
                    moving++;
                    if (!ticket || !r.Waited || gate.Ticket!=r.Ticket || gate.Due!=r.Due || now<gate.Due+Circuit.SillSeconds)
                        unassigned++;
                    if (ticket)
                    {
                        int load=1;
                        if (height<r.From-.20f && height>r.To+.20f)
                        {
                            float x=origin.x+1.5f+((gate.Ticket.Seat&1)==0?-.155f:.155f);
                            float z=origin.y+.5f+(gate.Ticket.Seat<2?-.135f:.135f);
                            if (Math.Abs(p.x-x)>.005f || Math.Abs(p.z-z)>.005f) seatErrors++;
                        }
                        foreach(var other in group)
                        {
                            if (other==r || other.Ticket==null) continue;
                            if (r.From==other.From && other.Ticket.Order<gate.Ticket.Order &&
                                other.Ticket.Pass>gate.Ticket.Pass) orderErrors++;
                            if (!animation.Observed.TryGetValue(other.Model,out var q) ||
                                Math.Abs(q.y-p.y)>.005f || q.z>=origin.y+1 || q.z<origin.y ||
                                Math.Abs(q.x-origin.x-1.5f)>.18f) continue;
                            load++;
                            if (other.From!=r.From) mixed++;
                            if (other.Rear!=r.Rear && other.From==r.From) bothSides++;
                            if (other.Ticket.Seat==gate.Ticket.Seat) seatErrors++;
                        }
                        maxLoad=Math.Max(maxLoad,load);
                        if (load==4) fullFrames++;
                    }
                    if (Math.Abs(p.x-origin.x-1.5f)<.18f && p.z<origin.y+1) r.Seen=true;
                    if (round==2 && !r.Replanned && (i%2==0 ? r.Walker.Transform.position.y==origin.z : height<Height-.5f-i*.18f))
                    {
                        r.Replanned=true;
                        if (r.Walker.Transform.position.y==origin.z) lateRefresh++;
                        r.Walker.RefreshPath();
                    }
                }
                if (Math.Abs(height-r.To)<.01f && p.z>=origin.y+1 && r.Seen && r.Walker.Transform.position.y==origin.z+r.To)
                {
                    r.Arrived=true;
                    arrivals++;
                }
                r.Previous=p;
            }
            previousFrame=now;
            peakDown=Math.Max(peakDown,moving);
            if (frame==880 || (frame==1200 && StartConfig.Staged)) SendGroup();
            if (frame==(StartConfig.Staged?1520:1200))
            {
                Log("rush result sent="+departures+" waits="+(animation.Waits-waitsAtStart)+
                    " boarded="+(animation.Boarded-boardsAtStart)+" arrived="+arrivals+" jumps="+drops+" peak="+peakDown+
                    " verified="+verified+" unassigned="+unassigned+" lateRefresh="+lateRefresh+
                    " early="+earlyEntries+" bypasses="+bypasses+" overlapSamples="+closeWaiters+" edgeChecks="+edgeChecks+
                    " boardJumps="+boardJumps+" maxLoad="+maxLoad+" seatErrors="+seatErrors+
                    " mixed="+mixed+" full="+fullFrames+" orderErrors="+orderErrors+" bothSides="+bothSides);
                animation.Report();
                Application.Quit();
            }
        }

        private void Rail(int height,bool open,int lanes=2,bool rear=false)
        {
            for (int lane=0;lane<lanes;lane++)
            {
                var p=origin+(rear?-Y:Y)+height*Z+lane*X;
                bool actual=connections.CanConnectInDirection(p,rear?Direction2D.Up:Direction2D.Down);
                if (blocks.GetPathObjectAt(p)==null || actual!=open)
                    throw new Exception("Path railing "+p+" open="+actual+" expected="+open);
            }
            Log("rail h="+height+" lanes="+lanes+" open="+open);
        }

        private void BothRoutes()
        {
            for(int h=2;h<=3;h++)
            {
                Rail(h,true,2,true);
                for(int i=0;i<2;i++)
                for(int j=0;j<2;j++)
                {
                    var a=origin+Y+h*Z+i*X;
                    var b=origin-Y+h*Z+j*X;
                    if (mesh.AreConnectedInstant(a,b) || mesh.AreConnectedRoadInstant(a,b) ||
                        mesh.AreConnectedInstant(b,a) || mesh.AreConnectedRoadInstant(b,a))
                        throw new Exception("Direct horizontal connection");
                    var corners=new List<PathCorner>();
                    if (nav.FindPathUnlimitedRange(NavigationCoordinateSystem.GridToWorld(a),
                        NavigationCoordinateSystem.GridToWorld(b),corners,out _) &&
                        !corners.Any(c=>c.Position.y!=a.z))
                        throw new Exception("Horizontal shortcut");
                }
            }
            foreach(var startSide in new[]{Y,-Y})
            foreach(var endSide in new[]{Y,-Y})
            for(int i=0;i<2;i++)
            for(int j=0;j<2;j++)
            {
                var a=origin+startSide+2*Z+i*X;
                var b=origin+endSide+3*Z+j*X;
                Check(a,b); Check(b,a);
            }
            Log("both sides passed");
        }

        // Change the real walk destination, not just the visible character.
        // Each rider has to complete a crossing and return on the other lane.
        private int changed, missed, jumps, reachedAgain, refreshed;
        private void CheckRedirect()
        {
            if (frame<160) return;
            Vector3 Landing(bool top,int lane) => NavigationCoordinateSystem.GridToWorld(
                origin+(top?Y+DeckRise*Z:-Y)+lane*X);
            if (frame==160)
            {
                if (animation.Waits!=0) throw new Exception("Unexpected ride before redirect test");
                foreach(var c in carriers)
                {
                    if (!c.TryGetComponent<Walker>(out var w)) continue;
                    var enterer=c.GetComponent<Enterer>();
                    if (enterer.IsInside) enterer.Exit();
                    bool down=group.Count%2!=0;
                    c.Transform.position=Landing(down,down?1:0);
                    c.GetComponent<MovementAnimator>().StopAnimatingMovement();
                    var m=c.GetComponent<CharacterModel>();
                    w.GoTo(destinations.Create(Landing(!down,down?1:0),0));
                    if (!w.CurrentDestinationReachable) throw new Exception("Initial destination unreachable");
                    group.Add(new Descent{ Walker=w,Model=m,From=down?DeckRise:0,To=down?0:DeckRise,Previous=c.Transform.position });
                    if (group.Count==8) break;
                }
                previousFrame=animation.SampleTime;
                Log("redirect start riders="+group.Count+" repeat="+repeatRedirect);
                return;
            }
            double now=animation.SampleTime;
            for(int i=0;i<group.Count;i++)
            {
                var r=group[i];
                if (r.Arrived || !animation.Observed.TryGetValue(r.Model,out var p)) continue;
                var h=p.y-origin.z;
                bool down=r.From>0;
                var goal=Landing(down,down?0:1);
                var delta=Math.Abs(h-r.From);
                if (r.Replanned && Math.Abs(p.y-r.Previous.y)>(now-previousFrame)*Circuit.Speed+.03)
                {
                    if (jumps<8) Log("redirect jump i="+i+" t="+now+" dt="+(now-previousFrame)+" from="+r.Previous+
                        " to="+p+" actual="+r.Walker.Transform.position+" scheduled="+animation.ObservedGate.ContainsKey(r.Model));
                    jumps++;
                }
                r.Previous=p;
                bool scheduled=animation.ObservedGate.TryGetValue(r.Model,out var g);
                if (!r.Replanned && scheduled && delta>2+2*(i/2) && delta<DeckRise-.5f)
                {
                    r.Ticket=g.Ticket;
                    Log("redirect change i="+i+" id="+r.Model.GameObject.GetHashCode()+" t="+now+" model="+p+" pos="+r.Walker.Transform.position+
                        " gate="+g.Start+" to="+g.End+" deadline="+g.Arrival);
                    r.Replanned=true;
                    changed++;
                    r.Walker.GoTo(destinations.Create(goal,0));
                    if (!r.Walker.CurrentDestinationReachable) throw new Exception("New goal unreachable");
                }
                else if (r.Replanned)
                {
                    if (!r.Seen && Math.Abs(h-r.To)<.02) r.Seen=true;
                    if (!r.Seen && (!scheduled || g.Ticket!=r.Ticket)) missed++;
                    if (repeatRedirect && !r.Refreshed && !r.Seen && delta>3+2*(i/2))
                    {
                        r.Walker.RefreshPath();
                        r.Refreshed=true;
                        refreshed++;
                    }
                    if (r.Seen && scheduled && g.Start.y==origin.z+r.To && g.End.y==origin.z+r.From &&
                        g.Ticket!=r.Ticket && now>g.Due) r.Waited=true;
                    if ((p-goal).sqrMagnitude<.015f && (r.Walker.Transform.position-goal).sqrMagnitude<.015f)
                    {
                        r.Arrived=true;
                        if (r.Seen && r.Waited) reachedAgain++;
                        else Log("redirect incomplete i="+i+" t="+now+" seen="+r.Seen+" return="+r.Waited);
                    }
                }
            }
            previousFrame=now;
            if (frame==1200 || group.All(r=>r.Arrived))
            {
                Log("redirect changed="+changed+" completed="+reachedAgain+" missed="+missed+" jumps="+jumps+
                    " arrived="+group.Count(r=>r.Arrived)+" refreshed="+refreshed);
                animation.Report();
                Application.Quit();
            }
        }

        private void CheckTriple()
        {
            if (frame<160) return;
            var start=NavigationCoordinateSystem.GridToWorld(door);
            var destination=deck?origin-X+2*Y+DeckRise*Z:origin+Y+X+6*Z;
            if (frame==160)
            {
                if (loader.IsNewGame) site=Place(OrderTemplate,destination,false);
                else if (site==null || site.Coordinates!=destination) throw new Exception("Missing saved order");
                selection.Select(site);
                Log("triple order "+destination+" "+OrderTemplate);
                if (deck)
                {
                    Check(origin-Y,origin+Y+DeckRise*Z,false);
                    Check(origin+Y+X+DeckRise*Z,origin-Y+X,false);
                }
            }
            if (frame==230 || frame==700) CaptureUI();
            if ((frame==235 || frame==520) && !site.IsFinished)
            {
                var accessible=site.GetComponent<ConstructionSiteAccessible>().Accessible;
                Log("triple district="+districts.IsOnInstantDistrictRoadSpill(accessible));
                foreach(var pos in accessible.Accesses)
                {
                    var corners=new List<PathCorner>();
                    bool ok=nav.FindRoadToTerrainPath(start,pos,out _,out float off,out float total);
                    Log("triple access "+pos+" supply="+ok+" off="+off+" cost="+total+
                        " walk="+nav.FindPathUnlimitedRange(start,pos,corners,out _)+
                        " path="+string.Join(" ",corners.Select(c=>c.Position)));
                }
            }
            if (frame%250==0) Log("triple frame="+frame+" logs="+buildSupply.Inventory.AmountInStock("Log")+
                " planks="+buildSupply.Inventory.AmountInStock("Plank")+
                " done="+site.IsFinished+" boarded="+animation.Boarded);
            if (site.IsFinished && builtAt==0) { builtAt=frame; Log("triple built "+frame); }
            if (builtAt>0 && frame==builtAt+70) CaptureUI();
            if (deck && frame==builtAt+90 && builtAt>0)
            {
                for(int i=0;i<2;i++)
                {
                    var p=origin+Y+i*X+DeckRise*Z;
                    if (blocks.GetPathObjectAt(p)==null) Place("Path",p);
                }
                Log("deck paths added after completion");
                gameCamera.MoveTargetTo(NavigationCoordinateSystem.GridToWorld(origin+2*Y+8*Z));
                gameCamera.HorizontalAngle=125f;
                gameCamera.SetZoomLevel(31f,0f);
            }
            if (deck && builtAt>0 && (frame==builtAt+160 || frame==builtAt+270))
            {
                // The public road ends outside the warehouse, one tile before its doorstep.
                var end=NavigationCoordinateSystem.GridToWorld(site.PositionedEntrance.Coordinates);
                var district=site.GetComponent<DistrictBuilding>();
                var home=buildSupply.GetComponent<DistrictCenter>();
                var lower=origin-Y;
                var upper=origin+Y+DeckRise*Z;
                Log("deck entrance connected="+(home!=null && district.District==home)+
                    " instantDistrict="+(district.InstantDistrict==home)+" from="+start+" to="+end+
                    " instant="+nav.FindInstantRoadPath(start,end,out _)+
                    " reverse="+nav.FindInstantRoadPath(end,start,out _)+" shaft="+mesh.AreConnectedRoadInstant(lower,upper+X)+
                    " approach="+nav.FindInstantRoadPath(start,NavigationCoordinateSystem.GridToWorld(lower),out _)+
                    " ride="+nav.FindInstantRoadPath(NavigationCoordinateSystem.GridToWorld(lower),end,out _)+
                    " last="+mesh.AreConnectedRoadInstant(upper,upper+X));
                if (frame==builtAt+160) CaptureUI();
            }
            if (deck && builtAt>0 && frame==builtAt+170)
            {
                selection.Unselect();
                gameCamera.HorizontalAngle=54f;
                gameCamera.VerticalAngle=24f;
                gameCamera.SetZoomLevel(32f,0f);
            }
            if (deck && builtAt>0 && frame==builtAt+240) CaptureUI();
            if (builtAt>0 && frame==builtAt+300 || frame==(deck?18000:2150) ||
                frame==950 && animation.Boarded==0 && !site.IsFinished && loader.IsNewGame)
            {
                animation.Report();
                if (deck) Log("deck finished="+site.IsFinished+" logs="+(initialLogs-buildSupply.Inventory.AmountInStock("Log"))+
                    " planks="+(initialPlanks-buildSupply.Inventory.AmountInStock("Plank")));
                Log("triple finished="+site.IsFinished+" remaining="+buildSupply.Inventory.AmountInStock("Plank"));
                Application.Quit();
            }
        }

        private void CaptureUI()
        {
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-logFile");
            if (i>=0 && i+1<args.Length)
                ScreenCapture.CaptureScreenshot(System.IO.Path.ChangeExtension(args[i+1],"lift"+frame+".png"));
        }

        private void CheckStranded()
        {
            var upper=origin+Y+SingleRise*Z;
            var landing=NavigationCoordinateSystem.GridToWorld(upper);
            var center=NavigationCoordinateSystem.GridToWorld(door);
            if (frame==145)
            {
                Check(origin+Y,upper,false);
                site=Place(Platform,above?upper+Z:upper,false);
                Log("platform order "+site.Coordinates);
            }
            if (frame<150) return;
            if (above && !sendTwo && !rescue)
            {
                if (frame==360 || frame==425 || frame==870 || frame==1020 || frame==1330 || frame==1460)
                    CaptureUI();
                if (frame==950)
                {
                    gameCamera.VerticalAngle=9f;
                    gameCamera.HorizontalAngle=108f;
                    gameCamera.SetZoomLevel(7.2f,0f);
                }
                if (frame==1230)
                {
                    gameCamera.HorizontalAngle=165f;
                    gameCamera.VerticalAngle=10f;
                    gameCamera.SetZoomLevel(6.6f,0f);
                }
                if (frame==1380) selection.Unselect();
            }
            if (sendTwo && dispatched==0 && site.IsFinished)
            {
                dispatched=frame;
                foreach (var c in carriers)
                {
                    if (c.IsCarrying || c.GetComponent<Enterer>().IsInside ||
                        !c.TryGetComponent<Walker>(out var w)) continue;
                    if (!nav.FindPathUnlimitedRange(c.Transform.position,landing,new List<PathCorner>(),out _)) continue;
                    c.GetComponent<BehaviorManager>().DisableComponent();
                    w.GoTo(destinations.Create(landing,0));
                    if (!w.CurrentDestinationReachable) throw new Exception("Test destination unreachable");
                    Log("sent "+c.GetComponent<EntityComponent>().EntityId+" from "+c.Transform.position);
                    testRiders.Add(c);
                    if (testRiders.Count==2) break;
                }
                if (testRiders.Count!=2) throw new Exception("Missing passengers");
            }
            if (dispatched>0 && released==0 && testRiders.All(c=>(c.Transform.position-landing).sqrMagnitude<.02f))
            {
                released=frame;
                foreach(var c in testRiders) c.GetComponent<BehaviorManager>().EnableComponent();
                Log("both arrived, AI enabled frame="+frame);
            }
            if (released>0)
            {
                int elapsed=frame-released;
                if (elapsed==70 || elapsed==270 || elapsed==420 || elapsed==600) CaptureUI();
                if (elapsed==300)
                {
                    gameCamera.HorizontalAngle=119f;
                    gameCamera.VerticalAngle=12f;
                    gameCamera.SetZoomLevel(6.6f,0f);
                }
                if (elapsed==485) selection.Select(testRiders[0]);
                if (elapsed==670) { animation.Report(); Application.Quit(); }
            }
            if (frame%100==0)
            {
                var route=new List<PathCorner>();
                bool outward=nav.FindPathUnlimitedRange(center,landing,route,out _);
                bool back=nav.FindPathUnlimitedRange(landing,center,route,out _);
                if (frame==200)
                {
                    Log("work count="+site.GetComponent<ConstructionSiteAccessible>().Accessible.Accesses.Count()+
                        " rise="+SingleRise);
                    foreach(var access in site.GetComponent<ConstructionSiteAccessible>().Accessible.Accesses)
                        Log("work position "+access+" assigned="+nav.FindRoadToTerrainPath(center,access,out _,out _,out _)+
                            " path="+nav.FindPathUnlimitedRange(center,access,route,out _));
                }
                int count=0,lost=0;
                foreach(var c in carriers)
                {
                    if (NavigationCoordinateSystem.WorldToGridInt(c.Transform.position)!=upper) continue;
                    count++;
                    if (!c.GetComponent<Citizen>().HasAssignedDistrict) lost++;
                    foreach(var s in c.GetComponent<StatusSubject>().ActiveStatuses)
                        Log("occupant "+c.GetComponent<EntityComponent>().EntityId+" "+s.StatusDescription+" "+s.AlertDescription+" alert="+s.ShowAlert);
                }
                Log("trap frame="+frame+" finished="+site.IsFinished+" up="+outward+" back="+back+
                    " onTile="+count+" districtless="+lost+" boarded="+animation.Boarded);
                if (!rescue && (frame==200 || frame==600 || frame==1100)) CaptureUI();
                if (!rescue && !sendTwo && frame==1100 && count>0)
                    selection.Select(carriers.First(c=>NavigationCoordinateSystem.WorldToGridInt(c.Transform.position)==upper));
            }
            if (rescue) { CheckRescue(upper,landing,center); return; }
            if (frame==1190) CaptureUI();
            if (frame==(sendTwo?3300:tall?2300:above?1520:1250)) { animation.Report(); Application.Quit(); }
        }

        private BlockObject returnFloor;
        private int trappedAt,completedAt,restoredAt,downAt,homeAt;
        private readonly HashSet<GoodCarrier> descending=new HashSet<GoodCarrier>();
        private readonly HashSet<GoodCarrier> returned=new HashSet<GoodCarrier>();

        private static bool HasStrandedAlert(GoodCarrier c)
        {
            foreach(var s in c.GetComponent<StatusSubject>().ActiveStatuses)
                if (s.ShowAlert && (s.AlertDescription=="Gestrandet" || s.AlertDescription=="Stranded")) return true;
            return false;
        }

        // Only issue a normal building order. No walker commands, district
        // assignments, extra paths or changes to the beavers' behaviour.
        private void CheckRescue(V upper,Vector3 landing,Vector3 center)
        {
            if (frame>=4200 || (trappedAt==0 && frame>2000))
            {
                animation.Report();
                throw new Exception("Recovery timeout");
            }
            bool Back() => nav.FindPathUnlimitedRange(landing,center,new List<PathCorner>(),out _);
            if (trappedAt==0)
            {
                if (!site.IsFinished || frame%10!=0) return;
                var trapped=carriers.Where(c=>NavigationCoordinateSystem.WorldToGridInt(c.Transform.position)==upper &&
                    !c.GetComponent<Citizen>().HasAssignedDistrict && HasStrandedAlert(c)).ToList();
                if (trapped.Count!=2 || Back()) return;
                trappedAt=frame;
                testRiders.AddRange(trapped);
                foreach(var c in testRiders) Log("stranded id="+c.GetComponent<EntityComponent>().EntityId);
                Log("rescue before frame="+frame+" back=False");
                gameCamera.HorizontalAngle=166f;
                gameCamera.VerticalAngle=12f;
                gameCamera.SetZoomLevel(7.7f,0f);
            }
            if (frame==trappedAt+40) CaptureUI();
            if (frame==trappedAt+70)
            {
                returnFloor=Place(Platform,upper+X-Z,false);
                Log("rescue order frame="+frame+" coordinate="+returnFloor.Coordinates);
            }
            if (returnFloor==null) return;
            if (!returnFloor.IsFinished)
            {
                if (frame==trappedAt+175) CaptureUI();
                if (frame%10==0 && Back()) throw new Exception("Premature return");
                return;
            }
            if (completedAt==0)
            {
                completedAt=frame;
                Log("rescue built frame="+frame);
            }
            if (restoredAt==0 && Back())
            {
                restoredAt=frame;
                Log("rescue route frame="+frame);
                speed.ChangeSpeed(1f);
            }
            bool clear=true;
            foreach(var c in testRiders)
            {
                var id=c.GetComponent<EntityComponent>().EntityId;
                var model=c.GetComponent<CharacterModel>();
                if (animation.ObservedGate.TryGetValue(model,out var gate) &&
                    gate.Start.y==upper.z && gate.End.y==origin.z &&
                    animation.Observed.TryGetValue(model,out var p) &&
                    p.y>origin.z+.08f && p.y<upper.z-.08f && p.x>origin.x+1f &&
                    descending.Add(c))
                {
                    Log("rescue descending id="+id+" frame="+frame+" position="+p);
                    if (downAt==0) downAt=frame;
                }
                bool assigned=c.GetComponent<Citizen>().HasAssignedDistrict;
                bool warning=HasStrandedAlert(c);
                var pos=c.Transform.position;
                if (!assigned || warning) clear=false;
                if (frame%150==0) Log("rescue status id="+id+" pos="+pos+" assigned="+assigned+" warning="+warning);
                if (descending.Contains(c) && pos.y<=origin.z+.01f && assigned && !warning &&
                    nav.FindPathUnlimitedRange(pos,center,new List<PathCorner>(),out _) && returned.Add(c))
                    Log("rescue returned id="+id+" frame="+frame+" position="+pos+" assigned=True warning=False");
            }
            if (downAt>0 && frame==downAt+5) CaptureUI();
            if (frame==completedAt+35) CaptureUI();
            if (returned.Count==2 && clear && homeAt==0)
            {
                homeAt=frame;
                selection.Select(testRiders[0]);
                Log("rescue home frame="+frame);
            }
            if (homeAt>0 && frame==homeAt+24) CaptureUI();
            if (homeAt>0 && frame==homeAt+100)
            {
                if (!clear || restoredAt==0 || !Back() || blocks.GetPathObjectAt(upper)!=null ||
                    blocks.GetPathObjectAt(upper+X)!=null) throw new Exception("Unstable rescue");
                animation.Report();
                Log("rescue passed");
                Application.Quit();
            }
        }

        private void CheckSingle()
        {
            var bottom=origin+Y;
            var upper=bottom+Z;
            var a=NavigationCoordinateSystem.GridToWorld(bottom);
            var b=NavigationCoordinateSystem.GridToWorld(upper);
            var path=new List<PathCorner>();
            if (frame==180)
            {
                Log("adapter "+nav.GetType().Name);
                Rail(1,true,1);
                Check(bottom,upper,false);
                if (nav.FindPathUnlimitedRange(b,a,path,out _) || nav.FindInstantRoadPath(b,a,out _))
                    throw new Exception("Invented return");
                entityService.Delete(singlePath);
            }
            if (frame==255)
            {
                Check(bottom,upper,false);
                Log("isolated on mesh="+nav.IsOnNavMesh(b));
                if (nav.FindPathUnlimitedRange(b,a,path,out _) || nav.FindPathUnlimitedRange(a,b+Vector3.right,path,out _))
                    throw new Exception("Phantom landing");
                var c=carriers.First(x=>x.TryGetComponent<Walker>(out _));
                passenger=c.GetComponent<Walker>();
                c.GetComponent<BehaviorManager>().DisableComponent();
                var enterer=c.GetComponent<Enterer>();
                if (enterer.IsInside) enterer.Exit();
                c.Transform.position=a;
                c.GetComponent<MovementAnimator>().StopAnimatingMovement();
                passenger.GoTo(destinations.Create(b,0));
                if (!passenger.CurrentDestinationReachable) throw new Exception("Walker failed to board");
                Log("one-way bare tile passed");
            }
            if (frame>255 && reached==0 && (passenger.Transform.position-b).sqrMagnitude<.01f)
            {
                reached=frame;
                Log("one-way arrived "+passenger.Transform.position);
                singleExtension=Place(LiftPlacement.Extension,origin+3*Z);
                for(int h=-1;h<=1;h++)
                    for(int i=0;i<2;i++) Place(Platform,origin-Y+i*X+h*Z);
            }
            if (reached>0 && frame==reached+85)
            {
                Log("before transfer "+passenger.Transform.position);
                if ((passenger.Transform.position-b).sqrMagnitude>.04f)
                    throw new Exception("Lost isolated landing");
                if (!nav.FindPathUnlimitedRange(b,a,path,out _) || !path.Any(p=>p.Position.y==a.y+2))
                    throw new Exception("Missing transfer via upper floor");
                Log("return via higher floor "+string.Join(" ",path.Select(p=>p.Position)));
                transferBoards=animation.Boarded;
                passenger.GoTo(destinations.Create(a,0));
                if (!passenger.CurrentDestinationReachable) throw new Exception("Walker failed to transfer");
            }
            if (reached>0 && passenger.Transform.position.y>a.y+1.9f) visitedHigher=true;
            if (reached>0 && frame>reached+85 && (passenger.Transform.position-a).sqrMagnitude<.01f)
            {
                if (!visitedHigher || animation.Boarded-transferBoards<2)
                    throw new Exception("Skipped transfer");
                Log("transfer arrived "+passenger.Transform.position);
                Place(Platform,bottom-X);
                Place(Platform,bottom-X+Y-Z);
                Place(Platform,bottom-2*X+Y-Z);
                Place(Platform,bottom-X+2*Y-Z);
                Place(Platform,bottom-2*X+2*Y-Z);
                Place("Stairs."+StartConfig.Faction,bottom-X+Y);
                foreach (var tile in new[]{upper,upper-X,bottom-X+2*Y,bottom-2*X+2*Y,
                                            bottom-2*X+Y,bottom-2*X,bottom-X})
                    Place("Path",tile);
                reached=-frame;
            }
            if (reached<0 && frame==-reached+65)
            {
                bool ok=nav.FindPathUnlimitedRange(b,a,path,out _);
                Log("stair route "+string.Join(" ",path.Select(p=>p.Position)));
                if (!ok || path.Any(p=>p.Position.y>a.y+1))
                    throw new Exception("Stairs not used");
                Log("stairs return passed");
                entityService.Delete(blocks.GetPathObjectAt(upper));
                entityService.Delete(singleFloor);
            }
            if (reached<0 && frame==-reached+125)
            {
                Disconnected(bottom,upper);
                entityService.Delete(singleExtension);
                Place(Platform,bottom+X);
            }
            if (reached<0 && frame==-reached+190)
            {
                Check(upper+X,bottom+X,false);
                if (nav.FindPathUnlimitedRange(a,b+Vector3.right,path,out _))
                    throw new Exception("Invented ascent");
                Log("single descent passed");
                Log("single checks passed");
                Application.Quit();
            }
            if (frame>1350) throw new Exception("Single timeout "+passenger?.Transform.position);
        }

        private void CheckShafts()
        {
            for (int h=0;h<=Height;h++)
            for (int lane=0;lane<2;lane++)
            {
                var p=origin+h*Z+lane*X;
                if(nav.IsOnNavMesh(NavigationCoordinateSystem.GridToWorld(p)))
                    throw new Exception("Shaft is a walkable destination "+p);
            }
            Log("no shaft destinations");
        }

        public void UpdateSingleton()
        {
            try
            {
                if (++frame==90)
                {
                    if (loader.IsNewGame && settlement.SettlementReference?.SettlementName==StartConfig.Name)
                        Setup();
                    else if (!loader.IsNewGame && triple && loader.LoadedSave.SaveName==(deck?"DeckPending":"TripleBeforeFix") &&
                             settlement.SettlementReference.SettlementName.StartsWith("PaternosterTest"))
                    {
                        foreach(var e in entities.Entities)
                            if(e.TryGetComponent<TemplateSpec>(out var spec))
                            {
                                if (spec.TemplateName==LiftPlacement.Main) origin=e.GetComponent<BlockObject>().Coordinates+Z;
                                if (spec.TemplateName==OrderTemplate && (deck || !e.GetComponent<BlockObject>().IsFinished))
                                    site=e.GetComponent<BlockObject>();
                                if (spec.TemplateName.StartsWith("DistrictCenter."))
                                {
                                    door=e.GetComponent<BlockObject>().PositionedEntrance.DoorstepCoordinates;
                                    buildSupply=e.GetComponent<SimpleOutputInventory>();
                                }
                            }
                        if (site==null || buildSupply==null || origin==V.zero) throw new Exception("Invalid triple test save");
                        Log("triple reload pending "+site.Coordinates);
                        if (deck)
                        {
                            initialLogs=initialPlanks=90;
                            buildSupply.Inventory.GiveExistingIgnoringCapacity(new GoodAmount("Water",150));
                            gameCamera.MoveTargetTo(NavigationCoordinateSystem.GridToWorld(origin+3*Y+10*Z));
                            gameCamera.HorizontalAngle=36f;
                            gameCamera.VerticalAngle=30f;
                            gameCamera.SetZoomLevel(20f,0f);
                            Log("deck base="+origin+" rise="+DeckRise+" dense="+dense);
                        }
                        speed.ChangeSpeed(deck?7f:3f);
                    }
                    else if (!loader.IsNewGame && loader.LoadedSave.SaveName=="Phase2" &&
                             settlement.SettlementReference.SettlementName.StartsWith("PaternosterTest"))
                    {
                        var lifts=new List<V>();
                        V? foundation=null;
                        foreach(var e in entities.Entities)
                            if(e.TryGetComponent<TemplateSpec>(out var spec))
                            {
                                if(spec.TemplateName==LiftPlacement.Extension) lifts.Add(e.GetComponent<BlockObject>().Coordinates);
                                if(spec.TemplateName==LiftPlacement.Main) foundation=e.GetComponent<BlockObject>().Coordinates;
                                if(spec.TemplateName.StartsWith("DistrictCenter."))
                                    door=e.GetComponent<BlockObject>().PositionedEntrance.DoorstepCoordinates;
                            }
                        if(lifts.Count+(foundation.HasValue?1:0)!=Height) throw new Exception("Missing lift after reload");
                        origin=foundation.HasValue?foundation.Value+Z:lifts.OrderBy(p=>p.z).First();
                        legacy=!foundation.HasValue;
                        Log("reload "+origin);
                    }
                    else throw new Exception("Test settlement check failed");
                }
                if (redirect && deck && triple && loader.IsNewGame) { CheckRedirect(); return; }
                if (triple) { CheckTriple(); return; }
                if (stranded && loader.IsNewGame) { CheckStranded(); return; }
                if (single && loader.IsNewGame) { CheckSingle(); return; }
                if (buildLift && loader.IsNewGame)
                {
                    if (frame>=100) CheckBuild();
                    return;
                }
                if (frame==130 && first!=null)
                {
                    var a=NavigationCoordinateSystem.GridToWorld(origin+Y);
                    var b=NavigationCoordinateSystem.GridToWorld(origin+Y+Z);
                    if (first.IsFinished || nav.FindInstantRoadPath(a,b,out _) ||
                        nav.FindPathUnlimitedRange(a,b,new List<PathCorner>(),out _))
                        throw new Exception("Premature access");
                    Log("construction isolated");
                    Rail(0,false);
                    Rail(1,false);
                    first.GetComponent<ConstructionSite>().FinishNow();
                }
                if (frame==180 && first!=null)
                {
                    animation.CheckAssembly(true,1);
                    Rail(0,true);
                    Rail(1,true);
                    Rail(2,false);
                    Check(origin+Y,origin+Y+Z);
                    Check(origin+Y+Z+X,origin+Y+X);
                    Disconnected(origin+Y,origin+Y+2*Z);
                    Log("upper return isolated");
                    for(int h=1;h<Height;h++) Place(LiftPlacement.Extension,origin+(h+2)*Z);
                    Log("extended");
                }
                if (frame==215 && loader.IsNewGame)
                {
                    if (bare)
                    {
                        var top=origin+UpperSide+Height*Z;
                        if (blocks.GetPathObjectAt(top)!=null || blocks.GetPathObjectAt(top+X)!=null)
                            throw new Exception("Path on bare landing");
                        Check(origin+Y,top,false);
                        Check(top+X,origin+Y+X,false);
                        CheckShafts();
                        Log("bare routes passed");
                        speed.ChangeSpeed(3f);
                    }
                    else
                    {
                        Rail(Height,true,1,cross);
                        Rail(0,true);
                        if (railView) View();
                        Check(origin+Y,origin+UpperSide+Height*Z,false);
                        Check(origin+UpperSide+Height*Z+X,origin+Y+X,false);
                        Log("single path and bare landing passed");
                        Place("Path",origin+UpperSide+X+Height*Z);
                        if (both)
                            for(int h=2;h<=Height;h++)
                                for(int i=0;i<2;i++) Place("Path",origin-Y+i*X+h*Z);
                        speed.ChangeSpeed(2f);
                    }
                }
                if (!bare && frame==335)
                {
                    animation.CheckAssembly(!legacy,Height);
                    if (!legacy)
                    {
                        Rail(0,true);
                        Rail(Height,true,2,cross);
                        if (railView) View();
                    }
                    CheckShafts();
                    if (both) BothRoutes();
                    if (first!=null)
                    {
                        Check(origin+Y+Z,origin+Y+2*Z);
                        Check(origin+Y+2*Z+X,origin+Y+Z+X);
                    }
                    for (int i=0;i<2;i++)
                    for (int j=0;j<2;j++)
                    {
                        var a=origin+Y+i*X; var b=origin+UpperSide+Height*Z+j*X;
                        Check(a,b); Check(b,a);
                    }
                    var start=NavigationCoordinateSystem.GridToWorld(door);
                    var end=NavigationCoordinateSystem.GridToWorld(origin+UpperSide+Height*Z);
                    if (!nav.FindInstantRoadPath(start,end,out _) ||
                        !nav.FindPathUnlimitedRange(start,end,new List<PathCorner>(),out _))
                        throw new Exception("District route missing");
                    Log("district road=True path=True");
                    Log("routes passed");
                    if(!loader.IsNewGame) { Application.Quit(); return; }
                    if (both) entityService.Delete(blocks.GetPathObjectAt(origin-Y+X+2*Z));
                    if(first!=null)
                        entityService.Delete(blocks.GetPathObjectAt(origin+Y+X+Z));
                }
                if (!bare && frame==435 && first!=null)
                {
                    Rail(1,true,1);
                    Rail(2,true);
                    if (both)
                    {
                        Rail(2,true,1,true);
                        Place("Path",origin-Y+X+2*Z);
                    }
                    Check(origin+Y,origin+Y+Z,false);
                    Check(origin+Y,origin+Y+Height*Z);
                    Check(origin+Y+Height*Z+X,origin+Y+X);
                    Place("Path",origin+Y+X+Z);
                }
                if (!bare && frame==535 && loader.IsNewGame)
                {
                    if(first!=null)
                    {
                        Rail(1,true);
                        if (both) Rail(2,true,2,true);
                        Check(origin+Y+Z,origin+Y+2*Z);
                    }
                    Log("stop checks passed");
                    if (Environment.GetCommandLineArgs().Contains("-liftSpeed300"))
                    {
                        // Exercise the real speed manager with the scale from
                        // GameSpeedThrottlerSpec at >=200 characters.
                        speed.ChangeSpeedScale(.4f);
                        speed.ChangeSpeed(7f);
                    }
                    else speed.ChangeSpeed(3f);
                }
                if (frame==550 && loader.IsNewGame) Log("time scale="+Time.timeScale);
                if (movie && loader.IsNewGame)
                {
                    if (frame==559) { speed.ChangeSpeed(1f); Time.captureDeltaTime=1f/30; }
                    if (frame>=FirstFrame && frame<FirstFrame+180) animation.Capture=View;
                    if (frame==FirstFrame+180) { Time.captureDeltaTime=0; speed.ChangeSpeed(3f); }
                }
                if (rush && frame>=560 && loader.IsNewGame)
                {
                    Rush();
                    return;
                }
                if (frame>=90)
                {
                    int moving=0;
                    foreach (var c in carriers)
                    {
                        if (!animation.Observed.TryGetValue(c.GetComponent<CharacterModel>(),out var p)) continue;
                        bool known=previous.TryGetValue(c,out var last);
                        previous[c]=p;
                        if (known && p.x>=origin.x && p.x<origin.x+2 && p.z>=origin.y && p.z<origin.y+1 &&
                            p.y>=origin.z && p.y<=origin.z+Height && (p-last).sqrMagnitude<.000001f)
                        {
                            if (!stillSince.TryGetValue(c,out float since)) stillSince[c]=Time.time;
                            else longestPause=Math.Max(longestPause,Time.time-since);
                        }
                        else stillSince.Remove(c);
                        if (!known || Math.Abs(p.y-last.y)<.001f || Math.Abs(p.y-Math.Round(p.y))<.07f) continue;
                        if (p.y-origin.z<.15f || p.y-origin.z>Height-.15f ||
                            p.z<origin.y || p.z>origin.y+1 || p.x<origin.x || p.x>origin.x+2) continue;
                        moving++;
                        var key=c.GetComponent<EntityComponent>().EntityId+" "+(c.IsCarrying?c.CarriedGoodId:"empty")
                            +(p.y>last.y?" up":" down")
                            +" lane="+(int)(p.x-origin.x);
                        if (observations.Add(key)) Log("rider "+key+" at "+p);
                        if (interrupt && frame>335 && interruptedAt==0 && p.y>last.y && p.y<origin.z+1)
                        {
                            interruptedRider=c;
                            interruptedAt=frame;
                            Log("remove upper path during ascent "+p);
                            entityService.Delete(blocks.GetPathObjectAt(origin+Y+X+Height*Z));
                        }
                    }
                    maxRiders=Math.Max(maxRiders,moving);
                    if (interruptedAt>0 && frame==interruptedAt+90)
                    {
                        Check(origin+Y,origin+Y+Height*Z,false);
                        var p=interruptedRider.Transform.position;
                        Log("interrupted rider "+p+" on mesh="+nav.IsOnNavMesh(p));
                        if (!nav.IsOnNavMesh(p)) throw new Exception("Stranded in shaft");
                        Place("Path",origin+Y+X+Height*Z);
                    }
                }
                if (capture && loader.IsNewGame)
                {
                    if (!sideView && animation.UpSamples>30)
                    {
                        sideView=true;
                        animation.Capture=View;
                    }
                    else if (animation.DownSamples>=12 && sideView && !downView)
                    {
                        downView=true;
                        animation.Capture=View;
                    }
                }
                if (frame==1500)
                {
                    animation.Report();
                    Log("finished="+site.IsFinished+" observations="+observations.Count+" simultaneous="+maxRiders);
                    Log("longest stationary time in shafts="+longestPause);
                    var save=new SaveReference("Phase2",settlement.SettlementReference);
                    saver.QueueSave(save,()=>{ Log("saved"); Application.Quit(); });
                }
                if (frame>2300) Application.Quit();
            }
            catch(Exception e)
            {
                Log(e.ToString()); Application.Quit(1);
            }
        }
    }
}
