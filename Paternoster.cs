using System.Collections.Generic;
using System.Collections.Concurrent;
using Bindito.Core;
using Timberborn.BlockSystem;
using Timberborn.Common;
using Timberborn.Localization;
using Timberborn.Navigation;
using Timberborn.SingletonSystem;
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
            Bind<LiftDirections>().AsSingleton();
            Bind<LiftAnimation>().AsSingleton();
            Bind<LiftBoarding>().AsSingleton();
            Bind<LiftNetwork>().AsSingleton();
            MultiBind<IBlockObjectValidator>().To<LiftPlacement>().AsSingleton();
            MultiBind<IPathTransformer>().To<LiftPathTransformer>().AsSingleton();
        }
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

    // A group identifies the direction from the road into the lift.
    public sealed class LiftDirections
    {
        public const float CostPerLevel = 1.25f;
        private readonly Dictionary<V,int> groups = new Dictionary<V,int>();
        private readonly Dictionary<int,V> offsets = new Dictionary<int,V>();
        public int Walk { get; }

        public LiftDirections(NavMeshGroupService service)
        {
            Walk = service.GetDefaultGroupId();
            foreach (var v in new[]{V.down,V.right,V.up,V.left})
            {
                int id = service.GetOrAddGroupId("Andi.Paternoster.Ride."+v.x+"."+v.y);
                groups.Add(v,id);
                offsets.Add(id,v);
            }
        }

        public int Group(V inward) => groups[inward];
        public bool TryOffset(int group, out V inward) => offsets.TryGetValue(group,out inward);
        public static V Across(V inward) => new V(-inward.y,inward.x,0);
    }

    // Only the two ordinary paths outside a stop may be destinations. No
    // navigation node is created on either platform, even at the top.
    public sealed class LiftNetwork : ILoadableSingleton
    {
        private sealed class Column
        {
            // Physical bottom -> height. The end turns are part of the footprint.
            public readonly SortedDictionary<int,int> Segments = new SortedDictionary<int,int>();
            public HashSet<NavMeshEdge> Edges = new HashSet<NavMeshEdge>();
        }

        private readonly Dictionary<(V,V),Column> columns = new Dictionary<(V,V),Column>();
        private readonly EventBus events;
        private readonly INavMeshService mesh;
        private readonly IBlockService blocks;
        private readonly LiftDirections directions;
        private readonly LiftAnimation animation;
        // FlowFieldPathBuilder omits the group on paths of just two nodes.
        // Match only the exact directed endpoints of currently active rides.
        private readonly ConcurrentDictionary<(V,V),int> links = new ConcurrentDictionary<(V,V),int>();
        public bool TryGroup(V start,V end,out int group) => links.TryGetValue((start,end),out group);

        public LiftNetwork(EventBus events, INavMeshService mesh, IBlockService blocks,
                           LiftDirections directions, LiftAnimation animation)
        {
            this.events=events;
            this.mesh=mesh;
            this.blocks=blocks;
            this.directions=directions;
            this.animation=animation;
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
            }
            else if (columns.Count!=0 && spec.TemplateName=="Path")
            {
                var p=obj.Coordinates;
                var tile=new V(p.x,p.y,0);
                foreach (var inward in new[]{V.down,V.right,V.up,V.left})
                {
                    var second = tile-LiftDirections.Across(inward);
                    if (columns.TryGetValue((tile,inward),out var a))
                        Refresh(tile,inward,a,added?null:obj);
                    if (columns.TryGetValue((second,inward),out var b))
                        Refresh(second,inward,b,added?null:obj);
                }
            }
        }

        private bool IsPath(V p,BlockObject removing)
        {
            var path=blocks.GetPathObjectAt(p);
            return path!=null && path!=removing && path.IsFinished &&
                   path.TryGetComponent<TemplateSpec>(out var spec) && spec.TemplateName=="Path";
        }

        private void Refresh(V origin,V inward,Column column,BlockObject removing)
        {
            var next = new HashSet<NavMeshEdge>();
            V? previous = null;
            int group = directions.Group(inward);

            void Stop(int level)
            {
                var p = origin + new V(0,0,level);
                if (!IsPath(p,removing) || !IsPath(p+LiftDirections.Across(inward),removing)) return;
                if (previous.HasValue)
                {
                    var lower = previous.Value;
                    float cost = 2f + (p.z-lower.z)*LiftDirections.CostPerLevel;
                    // A support platform blocks a straight edge through its
                    // floor. Link the two boarding tiles instead. The actual
                    // movement enters and leaves the same shaft via its road.
                    var upper=p+LiftDirections.Across(inward);
                    next.Add(NavMeshEdge.CreateGrouped(lower,upper,group,true,cost));
                    next.Add(NavMeshEdge.CreateGrouped(upper,lower,group,true,cost));
                }
                previous=p;
            }

            int roof=-1;
            bool hasTurns=false;
            foreach (var segment in column.Segments)
            {
                int z=segment.Key;
                int height=segment.Value;
                if (height>1 || z!=roof)
                {
                    previous=null;
                    // Existing saves with one-block modules keep their original stops.
                    hasTurns=height>1;
                    Stop(z+(hasTurns?1:0));
                }
                roof=z+height;
                // The highest occupied cell is the return. An extension
                // frees the old return level for passenger access.
                Stop(roof-(hasTurns?2:0));
            }
            foreach (var edge in column.Edges)
                if (!next.Contains(edge))
                {
                    links.TryRemove((edge.Start,edge.End),out _);
                    mesh.RemoveEdge(edge);
                }
            foreach (var edge in next)
                if (!column.Edges.Contains(edge))
                {
                    links[(edge.Start,edge.End)]=edge.GroupId;
                    mesh.AddEdge(edge);
                }
            column.Edges=next;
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

        public bool Transform(ref int index, ReadOnlyList<FlowFieldPathNode> path,
                              List<PathCorner> corners)
        {
            if (index+1>=path.Count) return false;
            int group=path[index].GroupId;
            if (path.Count==2 && group==directions.Walk)
            {
                if (Mathf.Abs(path[0].Position.y-path[1].Position.y)<.5f ||
                    !network.TryGroup(NavigationCoordinateSystem.WorldToGridInt(path[0].Position),
                                      NavigationCoordinateSystem.WorldToGridInt(path[1].Position),out group))
                    return false;
            }
            if (!directions.TryOffset(group,out var inward)) return false;
            int end=index+1;
            var start=NavigationCoordinateSystem.WorldToGridInt(path[index].Position);
            var target=NavigationCoordinateSystem.WorldToGridInt(path[end].Position);
            bool up=target.z>start.z;
            // The graph contains one public road step between two consecutive
            // rides. Stay aboard only when the next ride uses this same shaft.
            while (end+2<path.Count && path[end].GroupId==directions.Walk &&
                   path[end+1].GroupId==group)
            {
                var again=NavigationCoordinateSystem.WorldToGridInt(path[end+1].Position);
                var next=NavigationCoordinateSystem.WorldToGridInt(path[end+2].Position);
                if (again.x!=start.x || again.y!=start.y || again.z!=target.z ||
                    (next.z>target.z)!=up) break;
                target=next;
                end+=2;
            }

            var landing=new V(start.x,start.y,target.z);
            var board=NavigationCoordinateSystem.GridToWorld(start);
            var leave=NavigationCoordinateSystem.GridToWorld(landing);
            var entry=NavigationCoordinateSystem.GridToWorld(start+inward);
            var exit=NavigationCoordinateSystem.GridToWorld(landing+inward);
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
