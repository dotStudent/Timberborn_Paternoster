using System.Collections.Generic;
using System.Collections.Concurrent;
using System.IO;
using Timberborn.AssetSystem;
using Timberborn.Characters;
using Timberborn.CharacterModelSystem;
using Timberborn.LevelVisibilitySystem;
using Timberborn.Navigation;
using Timberborn.SingletonSystem;
using Timberborn.Timbermesh;
using UnityEngine;
using V = UnityEngine.Vector3Int;

namespace Andi.Paternoster
{
    // Each assembled stack is a rigid belt. Passengers cannot change its phase.
    public sealed class LiftAnimation : ILateUpdatableSingleton, IUnloadableSingleton
    {
        private readonly CharacterPopulation population;
        private readonly ILevelVisibilityService visibility;
        private readonly IAssetLoader assets;
        private readonly StaticMeshBuilder meshes;
        private readonly Dictionary<(V,V), SortedDictionary<int,int>> pending =
            new Dictionary<(V,V), SortedDictionary<int,int>>();
        private readonly Dictionary<(V,V), List<Rig>> columns = new Dictionary<(V,V), List<Rig>>();
        private GameObject platform, wheel;
        private readonly ConcurrentDictionary<V,Landing> stops = new ConcurrentDictionary<V,Landing>();
        private readonly ConcurrentDictionary<CharacterModel,LiftBoarding.Gate> passengers =
            new ConcurrentDictionary<CharacterModel,LiftBoarding.Gate>();
        internal void Schedule(CharacterModel model,LiftBoarding.Gate gate)
        {
            if (passengers.TryGetValue(model,out var old) && old.Landed &&
                old.Arrival+Circuit.SillSeconds>Time.timeAsDouble && old!=gate)
                gate.Finishing=old;
            passengers[model]=gate;
        }
        internal void Cancel(CharacterModel model,bool replanning=false)
        {
            if (replanning && passengers.TryGetValue(model,out var gate))
            {
                // A new route can begin on the exit road before the last
                // animation tick has played. Never expose the logical jump.
                if (gate.Landed) return;
                if (gate.Finishing!=null) { passengers[model]=gate.Finishing; return; }
            }
            passengers.TryRemove(model,out _);
        }
        private readonly Dictionary<(V,V),List<V>> stopKeys=new Dictionary<(V,V),List<V>>();
        internal bool HasStops => !stops.IsEmpty;
        internal bool TryStop(V tile,out Landing landing) => stops.TryGetValue(tile,out landing);
        internal readonly struct Landing
        {
            internal readonly Circuit Track;
            internal readonly double Offset;
            internal readonly CabinBookings Bookings;
            internal Landing(Circuit track,double offset,CabinBookings bookings)
            {
                Track=track;
                Offset=offset;
                Bookings=bookings;
            }
        }
#if PROBE
        private readonly Dictionary<Vector2Int,List<Rig>> tiles = new Dictionary<Vector2Int,List<Rig>>();
        internal System.Action Capture;
        internal readonly Dictionary<CharacterModel,Vector3> Observed=new Dictionary<CharacterModel,Vector3>();
        internal readonly Dictionary<CharacterModel,LiftBoarding.Gate> ObservedGate=new Dictionary<CharacterModel,LiftBoarding.Gate>();
        internal double SampleTime;
        internal int UpSamples,DownSamples,TopExits,BottomExits,TopTransfers,BottomTransfers;
        internal int Unsupported, LoadedTurns, Tilted, MotionErrors, Waits, Boarded, Resumed;
        internal float PeakError;
        internal void CheckAssembly(bool modern,int rise)
        {
            if (columns.Count!=1) throw new System.Exception("Wrong number of test columns");
            foreach (var list in columns.Values)
            {
                if (list.Count!=1 || list[0].Modern!=modern)
                    throw new System.Exception("Incorrect circuit after assembly");
                var rig=list[0];
                int wheels=0,platforms=0;
                foreach (Transform item in rig.Root.transform)
                {
                    if (!item.gameObject.activeInHierarchy ||
                        !item.GetComponent<MeshRenderer>().enabled ||
                        !item.GetComponent<MeshFilter>().sharedMesh)
                        throw new System.Exception("Missing lift rendering");
                    if (item.name.Contains("Wheel"))
                    {
                        float y=item.localPosition.y;
                        if (System.Math.Abs(y-(y>0?rise+1:Circuit.Bottom))>.001f)
                            throw new System.Exception("Wheel not at the end of the stack");
                        wheels++;
                    }
                    else
                    {
                        if (item.up.y<.999f) throw new System.Exception("Tilted cabin");
                        platforms++;
                    }
                }
                if (wheels!=(modern?2:0) || platforms<2)
                    throw new System.Exception("Missing platforms or returns");
                Debug.Log("[Lift] assembly rise="+rise+" wheels="+wheels+" platforms="+platforms);
            }
        }
        internal void Report()
        {
            Debug.Log("[Lift] cabins up="+UpSamples+" down="+DownSamples+
                " exitTop="+TopExits+" exitBottom="+BottomExits+" over="+TopTransfers+
                " under="+BottomTransfers+" waits="+Waits+" boarded="+Boarded+
                " resumed="+Resumed+" motionErrors="+MotionErrors+" peakMm="+Mathf.RoundToInt(PeakError*1000)+
                " unsupported="+Unsupported+" loadedTurns="+LoadedTurns+
                " tilted="+Tilted);
        }
#endif

        public LiftAnimation(CharacterPopulation population,ILevelVisibilityService visibility,
                             IAssetLoader assets,StaticMeshBuilder meshes)
        {
            this.population=population;
            this.visibility=visibility;
            this.assets=assets;
            this.meshes=meshes;
        }

        internal void Rebuild(V front,V inward,SortedDictionary<int,int> segments)
        {
            // Defer all Unity access until the main thread, after load/build events.
            pending[(front,inward)]=segments;
            // Publish the new physical stops before another walker can plan a ride.
            var key=(front,inward);
            if (stopKeys.TryGetValue(key,out var old))
                foreach (var tile in old) stops.TryRemove(tile,out _);
            stopKeys.Remove(key);
            if (segments.Count==0) return;
            var keys=new List<V>();
            stopKeys.Add(key,keys);
            VisitStacks(segments,(start,rise,modern)=>{
                if (!modern) return;
                var track=new Circuit(rise);
                var bookings=new CabinBookings(track);
                for (int h=0;h<=rise;h++)
                for (int lane=0;lane<2;lane++)
                {
                    var p=front+inward+lane*LiftDirections.Across(inward)+new V(0,0,start+h);
                    keys.Add(p);
                    stops[p]=new Landing(track,track.At(lane,h),bookings);
                }
            });
        }

        private static void VisitStacks(SortedDictionary<int,int> segments,System.Action<int,int,bool> visit)
        {
            int start=-1, roof=-1;
            bool modern=false;
            void Emit()
            {
                if (start>=0) visit(start+(modern?1:0),roof-start-(modern?3:0),modern);
            }
            foreach (var segment in segments)
            {
                if (segment.Key!=roof || segment.Value>1)
                {
                    Emit();
                    start=segment.Key;
                    modern=segment.Value>1;
                }
                roof=segment.Key+segment.Value;
            }
            Emit();
        }

        private GameObject Part(string name)
        {
            var data=assets.Load<BinaryData>("Buildings/Paths/Paternoster/"+name+".Model");
            using (var stream=new MemoryStream(data.Bytes))
            {
                var model=TimbermeshReader.ReadFromStream(stream);
                var obj=new GameObject("Paternoster "+name);
                obj.SetActive(false);
                meshes.BuildMesh(obj,model.Nodes[0]);
                return obj;
            }
        }

        private static void Free(GameObject part)
        {
            if (!part) return;
            Object.Destroy(part.GetComponent<MeshFilter>().sharedMesh);
            Object.Destroy(part);
        }

        public void Unload()
        {
            foreach (var list in columns.Values)
                foreach (var rig in list) Object.Destroy(rig.Root);
            columns.Clear();
            passengers.Clear();
            stops.Clear();
            stopKeys.Clear();
#if PROBE
            tiles.Clear();
#endif
            pending.Clear();
            Free(platform);
            Free(wheel);
        }

        private void UpdateColumns()
        {
            foreach (var change in pending)
            {
                var key=change.Key;
                if (columns.TryGetValue(key,out var old))
                {
                    foreach (var rig in old) Object.Destroy(rig.Root);
                    columns.Remove(key);
                }
                if (change.Value.Count==0) continue;
                if (!platform) platform=Part("Cabin");
                if (!wheel) wheel=Part("Wheel");
                var list=new List<Rig>();
                columns.Add(key,list);
                VisitStacks(change.Value,(start,rise,modern)=>{
                    var origin=key.Item1+key.Item2+new V(0,0,start);
                    list.Add(new Rig(this,origin,key.Item2,rise,modern));
                });
            }
            pending.Clear();
#if PROBE
            tiles.Clear();
            foreach (var column in columns)
                foreach (var rig in column.Value)
                {
                    if (!rig.Modern) continue;
                    for (int lane=0;lane<2;lane++)
                    for (int step=0;step<3;step++)
                    {
                        var p=column.Key.Item1+step*column.Key.Item2+lane*LiftDirections.Across(column.Key.Item2);
                        var tile=new Vector2Int(p.x,p.y);
                        if (!tiles.TryGetValue(tile,out var list)) tiles.Add(tile,list=new List<Rig>());
                        list.Add(rig);
                    }
                }
#endif
        }

        public void LateUpdateSingleton()
        {
#if PROBE
            Observed.Clear();
            ObservedGate.Clear();
            SampleTime=Time.timeAsDouble;
#endif
            if (pending.Count>0) UpdateColumns();
            double now=Time.timeAsDouble;
            if (!passengers.IsEmpty)
            foreach (var passenger in passengers)
            {
                var model=passenger.Key;
                var gate=passenger.Value;
                if (!model.Model ||
                    !TryStop(NavigationCoordinateSystem.WorldToGridInt(gate.Start),out var stop) ||
                    stop.Track.Length!=gate.Stop.Track.Length || stop.Offset!=gate.Stop.Offset ||
                    !gate.Display(model,now)) Cancel(model);
            }
            if (columns.Count==0) return;
            foreach (var list in columns.Values)
                foreach (var rig in list) rig.Tick(now,visibility.MaxVisibleLevel);
#if PROBE
            if (tiles.Count>0)
            {
                var people=population.Characters;
                for (int i=0;i<people.Count;i++)
                {
                    if (!people[i].TryGetComponent<CharacterModel>(out var model) || !model.Model) continue;
                    var p=model.Position;
                    Observed[model]=p;
                    if (passengers.TryGetValue(model,out var ticket)) ObservedGate[model]=ticket.Finishing??ticket;
                    if (tiles.TryGetValue(new Vector2Int(Mathf.FloorToInt(p.x),Mathf.FloorToInt(p.z)),out var list))
                        foreach (var rig in list) rig.Observe(model,p,now);
                }
            }
            Capture?.Invoke();
            Capture=null;
#endif
        }

        private sealed class Rig
        {
            internal readonly GameObject Root=new GameObject("Paternoster circuit");
            internal readonly bool Modern;
            private readonly LiftAnimation system;
            private readonly Circuit track;
            private readonly int rise;
            private readonly Transform[] cars;
            private readonly Transform upper,lower;
#if PROBE
            private double last=-1;
            private readonly HashSet<CharacterModel> riding=new HashSet<CharacterModel>();
#endif

            internal Rig(LiftAnimation system,V origin,V inward,int rise,bool modern)
            {
                this.system=system;
                this.rise=rise;
                Modern=modern;
                track=new Circuit(rise);
                Root.transform.SetPositionAndRotation(NavigationCoordinateSystem.GridToWorld(origin),
                    Quaternion.LookRotation(new Vector3(-inward.x,0,-inward.y)));
                cars=new Transform[modern?track.Count:2*(rise+1)];
                for (int i=0;i<cars.Length;i++)
                    cars[i]=Spawn(system.platform,modern?Vector3.zero:new Vector3(i%2,i/2,0));
                if (!modern) return;
                upper=Spawn(system.wheel,new Vector3(.5f,(float)track.Top,-.46f));
                lower=Spawn(system.wheel,new Vector3(.5f,(float)Circuit.Bottom,-.46f));
                upper.localScale=lower.localScale=new Vector3(1,1,.35f);
            }

            private Transform Spawn(GameObject source,Vector3 position)
            {
                var t=Object.Instantiate(source,Root.transform,false).transform;
                t.localPosition=position;
                return t;
            }

#if PROBE
            internal void Observe(CharacterModel person,Vector3 world,double now)
            {
                var p=Root.transform.InverseTransformPoint(world);
                int lane=Mathf.RoundToInt(p.x);
                // Feet on the fixed threshold are still outside the moving deck.
                if (lane<0 || lane>1 || Mathf.Abs(p.x-lane)>.18f || Mathf.Abs(p.z)>=Circuit.DeckEdge) return;
                if (p.y<-.01f || p.y>rise+.01f) { system.LoadedTurns++; return; }
                var error=(float)System.Math.Abs(track.Error(track.At(lane,p.y),now));
                system.PeakError=Mathf.Max(system.PeakError,error);
                if (error>.06f && system.Unsupported<8)
                    Debug.Log("[Lift] timing error="+error+" pos="+p.ToString("F4")+" t="+now+" id="+person.GameObject.GetHashCode());
                if (error>.06f) system.Unsupported++;
                if (Mathf.Abs(p.z)<.18f && person.Model.up.y<.999f) system.Tilted++;
                if (lane==0) system.UpSamples++; else system.DownSamples++;
                if (Mathf.Abs(p.z)<.18f) riding.Add(person);
                if (Mathf.Abs(p.z)>.20f && riding.Remove(person))
                {
                    if (lane==0 && p.y>rise-.25f) system.TopExits++;
                    if (lane==1 && p.y<.25f) system.BottomExits++;
                }
            }
#endif

            private static void Show(Transform body,int level)
            {
                bool visible=body.position.y<level+1;
                if (body.gameObject.activeSelf!=visible) body.gameObject.SetActive(visible);
            }

            internal void Tick(double now,int level)
            {
                if (!Modern)
                {
                    foreach (var car in cars) Show(car,level);
                    return;
                }
                var rotation=Quaternion.AngleAxis((float)(-now*Circuit.Speed*2*180/System.Math.PI%360),Vector3.forward);
                upper.localRotation=lower.localRotation=rotation;
                Show(upper,level);
                Show(lower,level);
                for(int i=0;i<cars.Length;i++)
                {
                    double phase=track.Phase(i,now);
                    track.Position(phase,out double x,out double y);
                    var pos=new Vector3((float)x,(float)y,0);
#if PROBE
                    if(last>=0)
                    {
                        var prev=cars[i].localPosition;
                        if(Vector3.Distance(prev,pos)>(now-last)*Circuit.Speed+.0001 ||
                           (now>last+.0001 && now-last<.25 && prev==pos)) system.MotionErrors++;
                        if(prev.x<.999f && x>=.999) system.TopTransfers++;
                        if(prev.x>.001f && x<=.001) system.BottomTransfers++;
                    }
#endif
                    cars[i].localPosition=pos;
                    Show(cars[i],level);
                }
#if PROBE
                last=now;
#endif
            }
        }
    }
}
