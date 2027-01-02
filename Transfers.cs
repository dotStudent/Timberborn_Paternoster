using System;
using System.Collections.Generic;
using System.Reflection;
using Bindito.Core;
using Timberborn.Navigation;
using Timberborn.WalkingSystem;
using UnityEngine;
using V = UnityEngine.Vector3Int;

namespace Andi.Paternoster
{
    internal readonly record struct Transfer(V Start,V End,V Enter,V Exit,int Group,int Walk)
    {
        internal Vector3 Board => NavigationCoordinateSystem.GridToWorld(Start);
        internal Vector3 Leave => NavigationCoordinateSystem.GridToWorld(End);
        internal float Cost => 2+Math.Abs(End.z-Start.z)*LiftDirections.CostPerLevel;
        internal void Append(List<PathCorner> path)
        {
            if (path.Count==0 || path[path.Count-1].Position!=Board)
                path.Add(new PathCorner(Board,1,Walk));
            path.Add(new PathCorner(NavigationCoordinateSystem.GridToWorld(Start+Enter),
                1/LiftDirections.CostPerLevel,Group));
            path.Add(new PathCorner(NavigationCoordinateSystem.GridToWorld(End+Exit),1,Walk));
            path.Add(new PathCorner(Leave,1,Walk));
        }
    }

    // NavMeshSource only accepts matching reverse edges. Keep asymmetric
    // transfers out of that graph, including district/road flood fills.
    public sealed class LiftTransfers : IProvisionListener
    {
        internal volatile Transfer[] Routes=Array.Empty<Transfer>();
        private readonly Dictionary<Type,FieldInfo> fields=new Dictionary<Type,FieldInfo>();
        private LiftNavigation adapter;

        public void Listen(object instance)
        {
            if (!(instance is Accessible || instance is Walker || instance is PositionDestinationFactory
#if PROBE
                  || instance is Tests.Probe
#endif
                )) return;
            var type=instance.GetType();
            if (!fields.TryGetValue(type,out var field))
            {
                string name="_navigationService";
#if PROBE
                if (instance is Tests.Probe) name="nav";
#endif
                field=type.GetField(name,BindingFlags.NonPublic|BindingFlags.Instance);
                fields.Add(type,field);
                if (field?.FieldType!=typeof(INavigationService))
                    Debug.LogWarning("[Paternoster] Single landing navigation unavailable for "+type);
            }
            if (field?.FieldType!=typeof(INavigationService) ||
                !(field.GetValue(instance) is INavigationService original) || original is LiftNavigation) return;
            if (adapter==null || adapter.Native!=original) adapter=new LiftNavigation(this,original);
            field.SetValue(instance,adapter);
        }
    }

    // Delegate all ordinary queries first. If there is no native route,
    // search the sparse set of directional landings. A walking leg must
    // independently succeed in the game, e.g. via stairs or another lift.
    internal sealed class LiftNavigation : INavigationService
    {
        internal readonly INavigationService Native;
        private readonly LiftTransfers transfers;
        private readonly NavigationDistance limits=new NavigationDistance();
        internal LiftNavigation(LiftTransfers transfers,INavigationService native)
        {
            this.transfers=transfers;
            Native=native;
        }
        public float HeuristicDistance(Vector3 a,Vector3 b) => Native.HeuristicDistance(a,b);
        public bool InStoppingProximity(Vector3 a,Vector3 b) => Native.InStoppingProximity(a,b);
        public bool IsOnNavMesh(Vector3 p) => Native.IsOnNavMesh(p);
        public Vector3? ClosestPositionOnNavMesh(Vector3 p,float d) => Native.ClosestPositionOnNavMesh(p,d);
        public bool FindRoadPath(Vector3 a,Vector3 b,out float d) => Native.FindRoadPath(a,b,out d);
        public bool FindInstantRoadPath(Vector3 a,Vector3 b,out float d) => Native.FindInstantRoadPath(a,b,out d);
        public bool FindTerrainPath(Vector3 a,Vector3 b,out float d) =>
            Native.FindTerrainPath(a,b,out d) || Alternate(a,b,null,null,out d,limits.ResourceBuildings);
        public bool FindRoadToTerrainPath(Vector3 a,Vector3 b,out Vector3 road,out float off,out float total)
        {
            if (Native.FindRoadToTerrainPath(a,b,out road,out off,out total)) return true;
            float best=float.PositiveInfinity;
            foreach(var ride in transfers.Routes)
            {
                if (!Leg(ride.Leave,b,null,out var walk) || walk+LiftDirections.TerrainStep>limits.DistrictTerrain ||
                    !Native.FindRoadToTerrainPath(a,ride.Board,out var last,out var extra,out var approach))
                    continue;
                float tail=extra+LiftDirections.TerrainStep+walk, cost=approach+ride.Cost+walk;
                if (tail>limits.DistrictTerrain || cost>=best) continue;
                road=last;
                off=tail;
                total=best=cost;
            }
            return best<float.PositiveInfinity;
        }
        public bool DestinationIsReachable(Vector3 a,Vector3 b) =>
            Native.DestinationIsReachable(a,b) || Alternate(a,b,null,null,out _);
        public bool DestinationIsReachableUnlimitedRange(Vector3 a,Vector3 b) =>
            Native.DestinationIsReachableUnlimitedRange(a,b) || Alternate(a,b,null,null,out _);
        public bool FindPath(Vector3 a,Vector3 b,List<PathCorner> path) =>
            Native.FindPath(a,b,path) || Alternate(a,b,null,path,out _);
        public bool FindPathUnlimitedRange(Vector3 a,Vector3 b,List<PathCorner> path,out float d) =>
            Native.FindPathUnlimitedRange(a,b,path,out d) || Alternate(a,b,null,path,out d);
        public bool FindPathUnlimitedRange(Vector3 a,IReadOnlyList<Vector3> ends,List<PathCorner> path,out float d) =>
            Native.FindPathUnlimitedRange(a,ends,path,out d) || Alternate(a,default,ends,path,out d);
        public bool FindRoadSpillOrTerrainPathUnlimitedRange(Vector3 a,IReadOnlyList<Vector3> ends,List<PathCorner> path,out float d) =>
            Native.FindRoadSpillOrTerrainPathUnlimitedRange(a,ends,path,out d) || Alternate(a,default,ends,path,out d);

        private bool Leg(Vector3 a,Vector3 b,List<PathCorner> path,out float cost)
        {
            path?.Clear();
            cost=0;
            if (a==b) return true;
            return Native.FindPathUnlimitedRange(a,b,path,out cost);
        }

        private bool Alternate(Vector3 start,Vector3 end,IReadOnlyList<Vector3> ends,
                               List<PathCorner> path,out float distance,float limit=float.PositiveInfinity)
        {
            distance=0;
            var rides=transfers.Routes;
            if (rides.Length==0) return false;
            var cost=new float[rides.Length];
            var parent=new int[rides.Length];
            var closed=new bool[rides.Length];
            for(int i=0;i<rides.Length;i++) cost[i]=float.PositiveInfinity;
            int current=-1, winner=-1;
            float best=float.PositiveInfinity;
            Vector3 goal=default;
            do
            {
                var here=current<0?start:rides[current].Leave;
                float soFar=current<0?0:cost[current];
                if (current>=0)
                {
                    closed[current]=true;
                    for (int j=0;j<(ends?.Count??1);j++)
                    {
                        var target=ends==null?end:ends[j];
                        if (Leg(here,target,null,out float tail) && soFar+tail<best && soFar+tail<=limit)
                        {
                            best=soFar+tail;
                            winner=current;
                            goal=target;
                        }
                    }
                }
                int next=-1;
                float min=best;
                for(int i=0;i<rides.Length;i++)
                {
                    if (closed[i]) continue;
                    float baseCost=soFar+rides[i].Cost;
                    if (baseCost<best && baseCost<=limit && baseCost<cost[i] &&
                        Leg(here,rides[i].Board,null,out float walk) && baseCost+walk<cost[i])
                    {
                        cost[i]=baseCost+walk;
                        parent[i]=current;
                    }
                    if (cost[i]<min && cost[i]<=limit) { min=cost[i]; next=i; }
                }
                current=next;
            } while(current>=0);
            if (winner<0) return false;
            if (path!=null)
            {
                var chain=new Stack<Transfer>();
                for(int i=winner;i>=0;i=parent[i]) chain.Push(rides[i]);
                var leg=new List<PathCorner>();
                var result=new List<PathCorner>();
                bool WalkTo(Vector3 target)
                {
                    if (!Leg(start,target,leg,out _)) return false;
                    foreach(var c in leg)
                        if (result.Count==0 || result[result.Count-1].Position!=c.Position) result.Add(c);
                    return true;
                }
                foreach(var ride in chain)
                {
                    if (!WalkTo(ride.Board)) return false;
                    ride.Append(result);
                    start=ride.Leave;
                }
                if (!WalkTo(goal)) return false;
                path.Clear();
                path.AddRange(result);
            }
            distance=best;
            return true;
        }
    }
}
