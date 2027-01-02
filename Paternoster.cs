using System.Collections.Generic;
using System.Collections.Concurrent;
using Bindito.Core;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockObjectAccesses;
using Timberborn.BlockObjectModelSystem;
using Timberborn.BlockSystem;
using Timberborn.TerrainSystem;
using Timberborn.BlueprintSystem;
using Timberborn.BuildingsNavigation;
using Timberborn.Common;
using Timberborn.Localization;
using Timberborn.MapStateSystem;
using Timberborn.Navigation;
using Timberborn.PathSystem;
using Timberborn.SingletonSystem;
using Timberborn.TemplateInstantiation;
using Timberborn.TemplateSystem;
using UnityEngine;
using V = UnityEngine.Vector3Int;

namespace Andi.Paternoster
{
    [Context("Game")]
    public sealed class LiftConfigurator : Configurator
    {
        protected override void Configure()
        {
            var transfers=new LiftTransfers();
            Bind<LiftTransfers>().ToInstance(transfers);
            AddProvisionListener(transfers);
            Bind<LiftDirections>().AsSingleton();
            Bind<LiftAnimation>().AsSingleton();
            Bind<LiftBoarding>().AsSingleton();
            Bind<LiftNetwork>().AsSingleton();
            Bind<LiftPathEntrance>().AsTransient();
            Bind<LiftConstructionAccess>().AsTransient();
            MultiBind<TemplateModule>().ToProvider(Entrances).AsSingleton();
            MultiBind<IBlockObjectValidator>().To<LiftPlacement>().AsSingleton();
            MultiBind<IPathTransformer>().To<LiftPathTransformer>().AsSingleton();
        }

        private static TemplateModule Entrances()
        {
            var builder=new TemplateModule.Builder();
            builder.AddDecorator<PaternosterEntranceSpec,LiftPathEntrance>();
            builder.AddDecorator<PaternosterExtensionSpec,LiftConstructionAccess>();
            return builder.Build();
        }
    }

    public sealed record PaternosterEntranceSpec : ComponentSpec;
    public sealed record PaternosterExtensionSpec : ComponentSpec;

    // Builders may deliver an extension on either long side of the supporting lift.
    // Leave support checks, inventory, reservations and work to the game.
    public sealed class LiftConstructionAccess : BaseComponent, IConstructionSiteAccessProvider,
        IUnfinishedStateListener, INavMeshListener
    {
        private readonly IBlockService blocks;
        private readonly MapSize map;
        private readonly INavMeshListenerEntityRegistry listeners;
        private BoundingBox lowerBounds;
        private static readonly V Z=new V(0,0,1);

        public LiftConstructionAccess(IBlockService blocks,MapSize map,INavMeshListenerEntityRegistry listeners)
        {
            this.blocks=blocks;
            this.map=map;
            this.listeners=listeners;
        }

        public IEnumerable<Vector3> GetAccesses()
        {
            var site=GetComponent<BlockObject>();
            int normal=site.CoordinatesAtBaseZ.z-1;
            int min=normal;
            var left=site.TransformCoordinates(V.zero)-Z;
            var right=site.TransformCoordinates(V.right)-Z;
            while (left.z>=0)
            {
                var part=blocks.GetBottomObjectAt(left);
                if (part==null || !part.IsFinished || part.Orientation!=site.Orientation ||
                    part!=blocks.GetBottomObjectAt(right) ||
                    !part.TryGetComponent<TemplateSpec>(out var spec)) break;
                if (spec.TemplateName==LiftPlacement.Main)
                {
                    min=part.CoordinatesAtBaseZ.z+1;
                    break;
                }
                if (spec.TemplateName!=LiftPlacement.Extension) break;
                left-=Z;
                right-=Z;
            }
            var a=site.TransformCoordinates(V.up);
            var b=site.TransformCoordinates(V.up+V.right);
            var back=site.TransformCoordinates(V.down)-a;
            bool At(V p,V q) => p.x==q.x && p.y==q.y;
            foreach (var access in GetComponent<BlockObjectAccessGenerator>().GenerateAccesses(min,map.TotalSize.z-1))
            {
                var p=NavigationCoordinateSystem.WorldToGridInt(access);
                if (p.z>=normal || At(p,a) || At(p,b) || At(p,a+back) || At(p,b+back))
                    yield return access;
            }
        }

        public void OnEnterUnfinishedState()
        {
            // The vanilla listener only watches the normal construction range.
            int z=GetComponent<BlockObject>().CoordinatesAtBaseZ.z;
            lowerBounds=GetComponent<BlockObjectAccessGenerator>().GenerateAccessBounds(0,z-2);
            listeners.RegisterNavMeshListener(this);
        }

        public void OnExitUnfinishedState() => listeners.UnregisterNavMeshListener(this);

        public void OnNavMeshUpdated(NavMeshUpdate update)
        {
            if (lowerBounds.Intersects(update.Bounds))
                GetComponent<ConstructionSiteAccessible>().Accessible.SetAccesses(GetAccesses(),null);
        }
    }

    // Let the game's dynamic path model open its own railing. No walkable
    // surface or navigation edge is added inside the shaft.
    public sealed class LiftPathEntrance : BaseComponent, IPathConnectionEnforcer
    {
        private readonly LiftNetwork network;
        public LiftPathEntrance(LiftNetwork network) { this.network=network; }
        public bool CanConnectPath(V origin,V target) => network.IsEntrance(origin,target);
    }

    public sealed class LiftPlacement : IBlockObjectValidator
    {
        public const string Main = "PaternosterStart";
        public const string Extension = "Paternoster1";
        private readonly IBlockService blocks;
        private readonly ILoc loc;

        public LiftPlacement(IBlockService blocks, ILoc loc)
        {
            this.blocks = blocks;
            this.loc = loc;
        }

        public bool IsValid(BlockObject obj, out string errorMessage)
        {
            errorMessage = null;
            if (!obj.IsPreview || !obj.TryGetComponent<TemplateSpec>(out var spec)) return true;
            if (spec.TemplateName != Extension && spec.TemplateName != Main) return true;

            var below = obj.TransformCoordinates(V.zero) - new V(0,0,1);
            var left = blocks.GetBottomObjectAt(below);
            var right = blocks.GetBottomObjectAt(obj.TransformCoordinates(V.right) - new V(0,0,1));
            if (spec.TemplateName == Main)
            {
                if (!IsLift(left) && !IsLift(right)) return true;
            }
            else if (IsLift(left) && left == right && left.Orientation == obj.Orientation)
                return true;
            errorMessage = loc.T("Andi.Paternoster.Alignment");
            return false;
        }

        private static bool IsLift(BlockObject obj) =>
            obj != null && obj.TryGetComponent<TemplateSpec>(out var spec) &&
            (spec.TemplateName == Main || spec.TemplateName == Extension);
    }

    // Axis fixes the physical lanes. Lower and Upper point from each road
    // towards the shaft. Both directions of a graph edge use the same group.
    public sealed class LiftDirections
    {
        public const float CostPerLevel = 1.25f;
        // District road spill follows terrain edges costing at most one.
        // One continuous ride consumes one step, irrespective of height.
        public const float TerrainStep = 1f;
        private readonly Dictionary<(V,V,V),int> groups = new Dictionary<(V,V,V),int>();
        private readonly Dictionary<int,(V Axis,V Lower,V Upper)> offsets = new Dictionary<int,(V,V,V)>();
        public int Walk { get; }

        public LiftDirections(NavMeshGroupService service)
        {
            Walk = service.GetDefaultGroupId();
            foreach (int sides in new[]{0,1,2,3})
            foreach (var v in new[]{V.down,V.right,V.up,V.left})
            {
                var name="Andi.Paternoster.Ride."+v.x+"."+v.y;
                int id=service.GetOrAddGroupId(sides==0?name:name+"."+sides);
                var key=(v,(sides&1)==0?v:-v,(sides&2)==0?v:-v);
                groups.Add(key,id);
                offsets.Add(id,key);
            }
        }

        public int Group(V axis,V lower,V upper) => groups[(axis,lower,upper)];
        public bool TryOffsets(int group,out (V Axis,V Lower,V Upper) route) => offsets.TryGetValue(group,out route);
        public static V Across(V inward) => new V(-inward.y,inward.x,0);
    }

    // Only landings outside the shafts may be destinations.
    public sealed class LiftNetwork : ILoadableSingleton, ILateUpdatableSingleton, ISingletonNavMeshListener
    {
        private sealed class Column
        {
            // Physical bottom -> height. The end turns are part of the footprint.
            public readonly SortedDictionary<int,int> Segments = new SortedDictionary<int,int>();
            public HashSet<NavMeshEdge> Edges = new HashSet<NavMeshEdge>();
            public HashSet<(V,V)> Entrances = new HashSet<(V,V)>();
            public readonly List<Transfer> Singles = new List<Transfer>();
            public readonly HashSet<V> Watched = new HashSet<V>();
            public bool Dirty;
        }

        private readonly Dictionary<(V,V),Column> columns = new Dictionary<(V,V),Column>();
        private readonly EventBus events;
        private readonly INavMeshService mesh;
        private readonly IBlockService blocks;
        private readonly LiftDirections directions;
        private readonly LiftAnimation animation;
        private readonly ITerrainService terrain;
        private readonly LiftTransfers transfers;
        private readonly Dictionary<Blueprint,bool> floors=new Dictionary<Blueprint,bool>();
        public void OnNavMeshUpdated(NavMeshUpdate update)
        {
            foreach (var column in columns.Values)
                if (!column.Dirty)
                    foreach (var p in column.Watched)
                        if (update.Bounds.Contains(p)) { column.Dirty=true; break; }
        }
        private readonly HashSet<(V,V)> entrances=new HashSet<(V,V)>();
        private readonly HashSet<V> dirtyPaths=new HashSet<V>();
        internal bool IsEntrance(V path,V shaft) => entrances.Contains((path,shaft));

        public void LateUpdateSingleton()
        {
            // Wait for native floor/wall changes to settle. Never modify the
            // graph in its own update notification.
            foreach (var item in columns)
                if (item.Value.Dirty)
                {
                    item.Value.Dirty=false;
                    Refresh(item.Key.Item1,item.Key.Item2,item.Value,null);
                }
            if (dirtyPaths.Count==0) return;
            foreach (var p in dirtyPaths)
            {
                var path=blocks.GetPathObjectAt(p);
                if (path!=null && path.IsFinished &&
                    path.TryGetComponent<BlockObjectModelController>(out var controller))
                    controller.UpdateModel();
            }
            dirtyPaths.Clear();
        }
        // FlowFieldPathBuilder can omit the group on a two-node route
        // and on the first terrain step of a longer road-spill route.
        // Match only the exact directed endpoints of currently active rides.
        private readonly ConcurrentDictionary<(V,V),int> links = new ConcurrentDictionary<(V,V),int>();
        public bool TryGroup(V start,V end,out int group) => links.TryGetValue((start,end),out group);

        public LiftNetwork(EventBus events, INavMeshService mesh, IBlockService blocks,
                           LiftDirections directions, LiftAnimation animation, ITerrainService terrain,
                           LiftTransfers transfers)
        {
            this.events=events;
            this.mesh=mesh;
            this.blocks=blocks;
            this.directions=directions;
            this.animation=animation;
            this.terrain=terrain;
            this.transfers=transfers;
        }

        public void Load() => events.Register(this);

        [OnEvent]
        public void Added(EnteredFinishedStateEvent e) => Change(e.BlockObject,true);

        [OnEvent]
        public void Removed(ExitedFinishedStateEvent e) => Change(e.BlockObject,false);

        private void Change(BlockObject obj, bool added)
        {
            if (!obj.TryGetComponent<TemplateSpec>(out var spec)) return;
            if (spec.TemplateName == LiftPlacement.Main || spec.TemplateName == LiftPlacement.Extension)
            {
                var front = obj.TransformCoordinates(V.up);
                var inward = obj.TransformCoordinates(V.zero)-front;
                var origin = new V(front.x,front.y,0);
                var key = (origin,inward);
                if (!columns.TryGetValue(key,out var column))
                {
                    if (!added) return;
                    columns.Add(key,column=new Column());
                }
                if (added) column.Segments[front.z] = obj.GetComponent<BlockObjectSpec>().Size.z;
                else column.Segments.Remove(front.z);
                Refresh(origin,inward,column,null);
                animation.Rebuild(origin,inward,column.Segments);
                if (column.Segments.Count==0) columns.Remove(key);
                column.Dirty=true;
            }
            else if (columns.Count!=0 && spec.TemplateName=="Path")
            {
                var p=obj.Coordinates;
                var tile=new V(p.x,p.y,0);
                foreach (var inward in new[]{V.down,V.right,V.up,V.left})
                foreach (var offset in new[]{V.zero,2*inward})
                {
                    var first=tile-offset;
                    var second = first-LiftDirections.Across(inward);
                    if (columns.TryGetValue((first,inward),out var a))
                        Refresh(first,inward,a,added?null:obj);
                    if (columns.TryGetValue((second,inward),out var b))
                        Refresh(second,inward,b,added?null:obj);
                }
            }
            else if (columns.Count!=0)
            {
                // A lone platform may have no native navigation edges at all.
                foreach (var p in obj.PositionedBlocks.GetOccupiedCoordinates())
                    foreach (var column in columns.Values)
                        if (column.Watched.Contains(p)) column.Dirty=true;
            }
        }

        private bool IsPath(V p,BlockObject removing)
        {
            if (!blocks.Contains(p)) return false;
            var path=blocks.GetPathObjectAt(p);
            return path!=null && path!=removing && path.IsFinished &&
                   path.TryGetComponent<TemplateSpec>(out var spec) && spec.TemplateName=="Path";
        }

        private bool GeneratesFloor(Blueprint blueprint)
        {
            if (floors.TryGetValue(blueprint,out var found)) return found;
            // This spec is internal in 1.1.2.9. Only needed for isolated tiles.
            foreach(var part in blueprint.Specs)
                if (part.GetType().Name=="BlockObjectNavMeshSettingsSpec" &&
                    part.GetType().GetProperty("GenerateFloorsOnStackable")?.GetValue(part) is true)
                    return floors[blueprint]=true;
            return floors[blueprint]=false;
        }

        private bool Surface(V p,BlockObject removing)
        {
            if (!blocks.Contains(p) || terrain.Underground(p)) return false;
            var path=blocks.GetPathObjectAt(p);
            if (path!=null && path!=removing && !IsPath(p,removing)) return false;
            if (HasStep(p)) return true;
            if (!terrain.OnGround(p))
            {
                var below=p-new V(0,0,1);
                if (!blocks.Contains(below)) return false;
                bool supported=false;
                foreach (var floor in blocks.GetObjectsAt(below))
                    if (floor!=removing && floor.IsFinished && floor.PositionedBlocks.HasStackableBlockAt(below)
                        && floor.TryGetComponent<TemplateSpec>(out var spec) && GeneratesFloor(spec.Blueprint))
                    {
                        supported=true;
                        break;
                    }
                if (!supported) return false;
            }
            // An isolated floor can have zero neighbours.
            return blocks.GetBottomObjectAt(p)==null;
        }

        // Never use our own vertical edges to establish support.
        private bool HasStep(V p) =>
            mesh.AreConnectedInstant(p,p+V.left) || mesh.AreConnectedInstant(p,p+V.right) ||
            mesh.AreConnectedInstant(p,p+V.up) || mesh.AreConnectedInstant(p,p+V.down);

        private readonly record struct Side(V Road,V In,bool Up,bool Down,bool Pair,bool Paths);

        private void Refresh(V origin,V inward,Column column,BlockObject removing)
        {
            var next = new HashSet<NavMeshEdge>();
            var openings=new HashSet<(V,V)>();
            var across=LiftDirections.Across(inward);
            var prior=new List<Side>();
            var previous=new List<Side>();
            var previousRoad=new List<Side>();
            var unpaved=new List<Side>();
            var current=new List<Side>(2);
            var singles=column.Singles;
            bool publish=singles.Count!=0;
            singles.Clear();
            column.Watched.Clear();

            void AddSide(V p,V into)
            {
                var below=p-new V(0,0,1);
                column.Watched.Add(p);
                column.Watched.Add(p+across);
                column.Watched.Add(below);
                column.Watched.Add(below+across);
                bool a=IsPath(p,removing), b=IsPath(p+across,removing);
                bool up=a || Surface(p,removing), down=b || Surface(p+across,removing);
                if (!up && !down) return;
                if (a) openings.Add((p,p+into));
                if (b) openings.Add((p+across,p+across+into));
                bool pair=up && down && ((a && b) || mesh.AreConnectedInstant(p,p+across));
                current.Add(new Side(p,into,up,down,pair,a && b));
            }

            void Link(Side from,Side to,bool road)
            {
                var lower=from.Road;
                var upper=to.Road+across;
                int rise=upper.z-lower.z;
                float cost=road ? 2f+rise*LiftDirections.CostPerLevel : LiftDirections.TerrainStep;
                int group=directions.Group(inward,from.In,to.In);
                next.Add(NavMeshEdge.CreateGrouped(lower,upper,group,road,cost));
                next.Add(NavMeshEdge.CreateGrouped(upper,lower,group,road,cost));
            }

            void Stop(int level)
            {
                var front=origin+new V(0,0,level);
                current.Clear();
                AddSide(front,inward);
                AddSide(front+2*inward,-inward);
                bool pair=false, road=false;
                foreach(var to in current)
                {
                    if (to.Pair)
                    {
                        pair=true;
                        foreach(var from in previous)
                            if (!from.Paths || !to.Paths) Link(from,to,false);
                        // Passing intermediate decks does not require the builder
                        // to get off, cross to the other lane and board again.
                        if (!to.Paths)
                            foreach(var from in previousRoad) Link(from,to,false);
                    }
                    if (to.Paths)
                    {
                        road=true;
                        foreach(var from in previousRoad) Link(from,to,true);
                        foreach(var from in unpaved) Link(from,to,false);
                    }
                    foreach(var from in prior)
                    {
                        if (from.Pair && to.Pair) continue;
                        int group=directions.Group(inward,from.In,to.In);
                        if (from.Up && to.Up)
                            singles.Add(new Transfer(from.Road,to.Road,from.In,to.In,group,directions.Walk));
                        if (from.Down && to.Down)
                            singles.Add(new Transfer(to.Road+across,from.Road+across,to.In,from.In,group,directions.Walk));
                    }
                }
                if (pair) previous.Clear();
                if (road) { previousRoad.Clear(); unpaved.Clear(); }
                foreach(var side in current)
                {
                    prior.Add(side);
                    if (side.Pair) previous.Add(side);
                    if (side.Paths) previousRoad.Add(side);
                    else if (side.Pair) unpaved.Add(side);
                }
            }

            int roof=-1;
            bool hasTurns=false;
            foreach (var segment in column.Segments)
            {
                int z=segment.Key;
                int height=segment.Value;
                if (height>1 || z!=roof)
                {
                    previous.Clear();
                    prior.Clear();
                    previousRoad.Clear();
                    unpaved.Clear();
                    // Existing saves with one-block modules keep their original stops.
                    hasTurns=height>1;
                    Stop(z+(hasTurns?1:0));
                }
                roof=z+height;
                // The highest occupied cell is the return. An extension
                // frees the old return level for passenger access.
                Stop(roof-(hasTurns?2:0));
            }
            // Timberborn drops nodes without neighbours. Keep an isolated
            // landing on the terrain mesh without connecting it to any other
            // tile, otherwise a walker can snap back to the floor below.
            void KeepLanding(V p)
            {
                if (!HasStep(p)) next.Add(NavMeshEdge.CreateGrouped(p,p,directions.Walk,false,1f));
            }
            foreach(var ride in singles)
            {
                KeepLanding(ride.Start);
                KeepLanding(ride.End);
            }
            foreach (var edge in column.Edges)
                if (!next.Contains(edge))
                {
                    if (edge.Start!=edge.End) links.TryRemove((edge.Start,edge.End),out _);
                    mesh.RemoveEdge(edge);
                }
            foreach (var edge in next)
                if (!column.Edges.Contains(edge))
                {
                    if (edge.Start!=edge.End) links[(edge.Start,edge.End)]=edge.GroupId;
                    mesh.AddEdge(edge);
                }
            column.Edges=next;
            foreach (var p in column.Entrances)
                if (!openings.Contains(p) && entrances.Remove(p)) dirtyPaths.Add(p.Item1);
            foreach (var p in openings)
                if (entrances.Add(p)) dirtyPaths.Add(p.Item1);
            column.Entrances=openings;
            if (publish || singles.Count!=0)
            {
                var routes=new List<Transfer>();
                foreach (var c in columns.Values) routes.AddRange(c.Singles);
                transfers.Routes=routes.ToArray();
            }
        }
    }

    public sealed class LiftPathTransformer : IPathTransformer
    {
        private readonly LiftDirections directions;
        private readonly LiftNetwork network;
        public LiftPathTransformer(LiftDirections directions,LiftNetwork network)
        {
            this.directions=directions;
            this.network=network;
        }

        private int GroupAt(ReadOnlyList<FlowFieldPathNode> path,int i)
        {
            int group=path[i].GroupId;
            if (group==directions.Walk && i+1<path.Count &&
                Mathf.Abs(path[i].Position.y-path[i+1].Position.y)>=.5f &&
                network.TryGroup(NavigationCoordinateSystem.WorldToGridInt(path[i].Position),
                    NavigationCoordinateSystem.WorldToGridInt(path[i+1].Position),out int ride))
                return ride;
            return group;
        }

        public bool Transform(ref int index, ReadOnlyList<FlowFieldPathNode> path,
                              List<PathCorner> corners)
        {
            if (index+1>=path.Count) return false;
            int group=GroupAt(path,index);
            if (!directions.TryOffsets(group,out var route)) return false;
            int end=index+1;
            var start=NavigationCoordinateSystem.WorldToGridInt(path[index].Position);
            var target=NavigationCoordinateSystem.WorldToGridInt(path[end].Position);
            bool up=target.z>start.z;
            if (start.z==target.z) return false;
            // Road spill can pass the requested floor and return over a
            // terrain edge marked as walking. Resolve the reversal before
            // vanilla smoothing can turn that second leg into a diagonal.
            if (end+1<path.Count && directions.TryOffsets(GroupAt(path,end),out var back) &&
                back.Axis==route.Axis && (up?back.Upper==route.Upper:back.Lower==route.Lower))
            {
                var last=NavigationCoordinateSystem.WorldToGridInt(path[end+1].Position);
                if (last.z!=start.z && (up?last.z<target.z:last.z>target.z))
                {
                    bool directUp=last.z>start.z;
                    var otherLane=(up?1:-1)*LiftDirections.Across(route.Axis);
                    var boardTile=up==directUp?start:start+otherLane;
                    var exitTile=up==directUp?last+otherLane:last;
                    if (network.TryGroup(boardTile,exitTile,out int directGroup) &&
                        directions.TryOffsets(directGroup,out var direct) && direct.Axis==route.Axis)
                    {
                        if (boardTile!=start) corners.Add(new PathCorner(path[index].Position,1f,directions.Walk));
                        start=boardTile;
                        target=exitTile;
                        up=directUp;
                        route=direct;
                        end++;
                    }
                }
            }
            var into=up?route.Lower:route.Upper;
            var outOf=up?route.Upper:route.Lower;
            var shaft=start+into;
            // The graph contains one public road step between two consecutive
            // rides. Stay aboard only when the next ride uses this same shaft.
            while (end+2<path.Count && path[end].GroupId==directions.Walk &&
                   directions.TryOffsets(GroupAt(path,end+1),out var continuation) &&
                   continuation.Axis==route.Axis)
            {
                var again=NavigationCoordinateSystem.WorldToGridInt(path[end+1].Position);
                var next=NavigationCoordinateSystem.WorldToGridInt(path[end+2].Position);
                var join=up?continuation.Lower:continuation.Upper;
                if (join!=outOf || again+join!=new V(shaft.x,shaft.y,target.z) ||
                    next.z==target.z || (next.z>target.z)!=up) break;
                outOf=up?continuation.Upper:continuation.Lower;
                target=next;
                end+=2;
            }

            group=up?directions.Group(route.Axis,into,outOf):directions.Group(route.Axis,outOf,into);
            var landing=new V(shaft.x,shaft.y,target.z)-outOf;
            var board=NavigationCoordinateSystem.GridToWorld(start);
            var leave=NavigationCoordinateSystem.GridToWorld(landing);
            var entry=NavigationCoordinateSystem.GridToWorld(shaft);
            var exit=NavigationCoordinateSystem.GridToWorld(landing+outOf);
            corners.Add(new PathCorner(board,1f,directions.Walk));
            corners.Add(new PathCorner(entry,1f/LiftDirections.CostPerLevel,group));
            corners.Add(new PathCorner(exit,1f,directions.Walk));
            if (end+1<path.Count && path[end].GroupId==directions.Walk && path[end+1].Position==leave)
                end++;
            else if (path[end].Position!=leave)
                corners.Add(new PathCorner(leave,1f,directions.Walk));
            index=end;
            return true;
        }
    }
}
