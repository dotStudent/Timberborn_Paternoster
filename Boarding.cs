using System;
using System.Collections;
using System.Collections.Generic;
using Timberborn.Characters;
using Timberborn.CharacterModelSystem;
using Timberborn.CharacterMovementSystem;
using Timberborn.Navigation;
using Timberborn.SingletonSystem;
using Timberborn.TickSystem;
using Timberborn.WalkingSystem;
using UnityEngine;

namespace Andi.Paternoster
{
    // Keep the game's destination, path invalidation and movement animation.
    // Only the follower of a route containing our shaft gets extra waypoints.
    public sealed class LiftBoarding : ILoadableSingleton, IPostLoadableSingleton, IUnloadableSingleton
    {
        private readonly EventBus events;
        private readonly CharacterPopulation population;
        private readonly ITickService ticks;
        private readonly LiftDirections directions;
        private readonly LiftAnimation lifts;
        private readonly INavigationService navigation;
        private readonly Dictionary<Character,Walker> attached=new Dictionary<Character,Walker>();
        private readonly Dictionary<Walker,Ride> active=new Dictionary<Walker,Ride>();

        public LiftBoarding(EventBus events,CharacterPopulation population,ITickService ticks,
                            LiftDirections directions,LiftAnimation lifts,INavigationService navigation,LiftTransfers transfers)
        {
            this.events=events;
            this.population=population;
            this.ticks=ticks;
            this.directions=directions;
            this.lifts=lifts;
            this.navigation=new LiftNavigation(transfers,navigation);
        }

        public void Load() => events.Register(this);
        public void PostLoad()
        {
            foreach(var person in population.Characters) Attach(person);
        }
        public void Unload()
        {
            // Timberborn may already have discarded the component cache.
            foreach(var walker in attached.Values)
            {
                walker.StartedNewPath-=Plan;
                Forget(walker);
            }
            attached.Clear();
            events.Unregister(this);
        }
        [OnEvent] public void Created(CharacterCreatedEvent e) => Attach(e.Character);
        [OnEvent] public void Killed(CharacterKilledEvent e) => Detach(e.Character);
        private void Attach(Character person)
        {
            if (attached.ContainsKey(person) || !person.TryGetComponent<Walker>(out var walker)) return;
            attached.Add(person,walker);
            walker.StartedNewPath+=Plan;
        }
        private void Detach(Character person)
        {
            if (!attached.TryGetValue(person,out var walker)) return;
            attached.Remove(person);
            walker.StartedNewPath-=Plan;
            Forget(walker);
        }
        private void Forget(Walker walker,bool replanning=false,bool resumed=false)
        {
            if (!active.TryGetValue(walker,out var ride)) return;
            walker.PathFollower.MovedAlongPath-=ride.Moved;
            if (!resumed) ride.Cancel(replanning);
            active.Remove(walker);
        }

        private void Plan(object sender,StartedNewPathEventArgs args)
        {
            var walker=(Walker)sender;
            active.TryGetValue(walker,out var previous);
            if (!lifts.HasStops) { Forget(walker); return; }
            var path=walker.PathCorners;
            var ride=AppendRoute(walker,path,null);
            bool resumed=ride!=null && previous!=null && ride.Resume(previous);
            if (!resumed && previous!=null && path.Count>0)
            {
                var continuing=previous.FinishCrossing(navigation,path[path.Count-1].Position,directions.Walk,out var tail);
                if (continuing!=null)
                {
                    ride=AppendRoute(walker,tail,continuing);
                    resumed=true;
                }
            }
#if PROBE
            if (!resumed && previous!=null) previous.LogInterruption();
#endif
            Forget(walker,true,resumed);
            if (ride==null) return;
            active.Add(walker,ride);
            walker.PathFollower.MovedAlongPath+=ride.Moved;
            walker.PathFollower.StartMovingAlongPath(ride);
        }

        private Ride AppendRoute<T>(Walker walker,T path,Ride ride) where T:IReadOnlyList<PathCorner>
        {
            for(int i=0;i<path.Count;i++)
            {
                var entry=path[i];
                if (i==0 || i+2>=path.Count || !directions.TryOffsets(entry.GroupId,out var route) ||
                    !lifts.TryStop(NavigationCoordinateSystem.WorldToGridInt(entry.Position),out var stop))
                {
                    if (ride!=null) ride.Path.Add(entry);
                    continue;
                }
                if (ride==null)
                {
                    ride=new Ride(walker,ticks,lifts);
                    for(int j=0;j<i;j++) ride.Path.Add(path[j]);
                }
                var axis=new Vector3(-route.Axis.x,0,-route.Axis.y);
                var lower=route.Lower==route.Axis?axis:-axis;
                var upper=route.Upper==route.Axis?axis:-axis;
                var exit=path[++i];
                bool up=exit.Position.y>entry.Position.y;
                ride.Insert(entry,exit,axis,up?lower:upper,up?upper:lower,stop,directions.Walk);
            }
            return ride;
        }

        internal sealed class Gate
        {
            internal int Index;
            internal bool Passed;
            internal bool Landed;
            internal Gate Finishing;
            internal Vector3 Start,End,Axis,Outward,Leave;
            internal CabinBookings.Ticket Ticket;
            internal bool InLine;
            internal Vector3 WaitingPosition;
            internal LiftAnimation.Landing Stop;
            internal double Due => Ticket==null ? double.NaN : Ticket.Board-Circuit.SillSeconds;
            private const double Step=.18;
            internal const float Threshold=.53125f;
            internal const float WalkOff=.625f;
            internal double Arrival => Ticket.Exit;
            private void WaitOnRoad(CharacterModel model,Vector3 side,float column,double now)
            {
                if (!InLine)
                {
                    var p=model.Position;
                    var relative=p-Start;
                    float depth=Vector3.Dot(relative,Outward);
                    // Leave the normal approach, including stairs, to the game.
                    if (Mathf.Abs(relative.y)>.01f || depth<.5f || depth>1.45f ||
                        Mathf.Abs(Vector3.Dot(relative,side))>.45f) return;
                    WaitingPosition=p;
                    InLine=true;
                }
                // Only the next group approaches the edge. Everyone else
                // waits on the rear half of the same public path tile.
                double interval=Stop.Track.Pitch/Circuit.Speed;
                float behind=Mathf.Clamp01((float)((Due-now-interval+.30)/.30));
                float depthAtRest=.66f+.24f*(Ticket.Seat/2)+behind*.48f;
                var place=Start+Outward*depthAtRest+side*(column*.21f);
                var edge=Start+Outward*Threshold+side*(column*.155f);
                float approach=Mathf.Clamp01(1-(float)((Due-now)/Circuit.ApproachSeconds));
                var goal=Vector3.Lerp(place,edge,approach);
                WaitingPosition=Vector3.MoveTowards(WaitingPosition,goal,2.7f*Time.deltaTime);
                model.Position=WaitingPosition;
                model.Rotation=Quaternion.RotateTowards(model.Rotation,Quaternion.LookRotation(-Outward),450*Time.deltaTime);
            }

            internal bool Display(CharacterModel model,double now)
            {
                if (Finishing!=null)
                {
                    if (Finishing.Display(model,now)) return true;
                    Finishing=null;
                }
                // Seat coordinates belong to the cabin, not the boarding side.
                var side=Vector3.Cross(Vector3.up,Axis);
                float column=(Ticket.Seat&1)==0?-1:1;
                if (now<Due)
                {
                    WaitOnRoad(model,side,column,now);
                    return true;
                }
                var spacing=side*(column*.155f);
                double elapsed=now-Due-Circuit.SillSeconds;
                double left=Arrival-now;
                if (left < -Circuit.SillSeconds)
                {
                    // A frame may skip the entire step off the sill. When the
                    // walker has already stopped on the landing there may be
                    // no subsequent movement tick to move its model off the deck.
                    var visible=model.Position-End;
                    var actual=model.Transform.position;
                    if (Mathf.Abs(visible.y)<.45f && Mathf.Abs(Vector3.Dot(visible,side))<.5f &&
                        Mathf.Abs(Vector3.Dot(visible,Leave))<.5f &&
                        Mathf.Abs(actual.y-End.y)<.01f && Vector3.Dot(actual-End,Leave)>=.5f)
                        model.Position=actual;
                    return false;
                }
                if (elapsed<0)
                    model.Position=Start+spacing+Outward*Mathf.Lerp(Threshold,Circuit.DeckEdge,(float)((now-Due)/Circuit.SillSeconds));
                else if (left<0)
                    model.Position=End+Vector3.Lerp(Leave*Circuit.DeckEdge+spacing,Leave*WalkOff,(float)(-left/Circuit.SillSeconds));
                else
                {
                    // Enter and leave diagonally, with feet at deck height throughout.
                    double edge=Math.Max(0,1-Math.Min(elapsed,left)*Circuit.Speed/Step);
                    float depth=Ticket.Seat<2?-.135f:.135f;
                    model.Position=Start+spacing+Vector3.up*(float)(Math.Sign(End.y-Start.y)*elapsed*Circuit.Speed)
                        +Vector3.Lerp(Axis*depth,(elapsed<left?Outward:Leave)*Circuit.DeckEdge,(float)edge);
                    var upright=Quaternion.Euler(0,model.Rotation.eulerAngles.y,0);
                    model.Rotation=Quaternion.RotateTowards(upright,Quaternion.LookRotation(Leave),450*Time.deltaTime);
                }
                return true;
            }
#if PROBE
            internal bool Counted;
#endif
        }

        private sealed class Ride : IReadOnlyList<PathCorner>
        {
            internal readonly List<PathCorner> Path=new List<PathCorner>();
            // Absolute speeds in blocks per second for the gated segments.
            // PathFollower multiplies a corner's factor by the walker's speed
            // at the instant of movement. Goods can change it between ticks.
            private readonly Dictionary<int,float> absolute=new Dictionary<int,float>();
            public int Count => Path.Count;
            public PathCorner this[int index]
            {
                get
                {
                    var p=Path[index];
                    if (!absolute.TryGetValue(index,out float target)) return p;
                    float walk=speed.GetWalkerSpeedAtCurrentPosition();
                    return new PathCorner(p.Position,target/Mathf.Max(.001f,walk),p.GroupId);
                }
            }
            public IEnumerator<PathCorner> GetEnumerator()
            {
                for(int i=0;i<Count;i++) yield return this[i];
            }
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
            private readonly List<Gate> gates=new List<Gate>();
            private readonly Walker walker;
            private readonly WalkerSpeedManager speed;
            private readonly ITickService ticks;
            private readonly LiftAnimation lifts;
            private double nextTick=double.PositiveInfinity;
            private Gate current;
            private int part;
            private readonly CharacterModel model;

            internal void Cancel(bool replanning)
            {
                if (current!=null && current.Ticket!=null)
                    current.Stop.Bookings.Release(current.Ticket);
                if (model!=null) lifts.Cancel(model,replanning);
            }
#if PROBE
            internal void LogInterruption()
            {
                var now=Time.timeAsDouble;
                if (current?.Ticket!=null && now>current.Due && now<current.Arrival && !current.Landed)
                    Debug.Log("[Lift] interrupted id="+model.GameObject.GetHashCode()+" t="+now+" model="+model.Position+
                        " walker="+walker.Transform.position+" trip="+current.Start+" to="+current.End+" until="+current.Arrival);
            }
#endif

            // While aboard, the simulated walker is still on the boarding tile.
            // A new task planned there must not pull the visible rider off the
            // moving deck. Keep the booked leg, then walk from the real exit.
            internal Ride FinishCrossing(INavigationService navigation,Vector3 goal,int walk,out List<PathCorner> tail)
            {
                tail=null;
                var old=current;
                var now=Time.timeAsDouble;
                if (old?.Ticket==null || old.Passed || old.Landed || now<old.Due || now>=old.Arrival ||
                    NavigationCoordinateSystem.WorldToGridInt(walker.Transform.position)!=
                        NavigationCoordinateSystem.WorldToGridInt(old.Start+old.Outward) ||
                    !lifts.TryStop(NavigationCoordinateSystem.WorldToGridInt(old.Start),out var stop) ||
                    stop.Bookings!=old.Stop.Bookings) return null;
                var landing=old.End+old.Leave;
                if (!navigation.IsOnNavMesh(landing)) return null;
                tail=new List<PathCorner>();
                if (goal==landing) tail.Add(new PathCorner(landing,1,walk));
                else if (!navigation.FindPathUnlimitedRange(landing,goal,tail,out _) || tail.Count==0)
                    return null;

                var result=new Ride(walker,ticks,lifts);
                int group=Path[old.Index+2].GroupId;
                result.Insert(new PathCorner(old.Start,1,group),new PathCorner(old.End,1,walk),
                              old.Axis,old.Outward,old.Leave,stop,walk);
                return result.Resume(this)?result:null;
            }

            // The game can refresh an unchanged route every few ticks. The
            // follower starts a replacement list at index 1. Keep the current
            // leg and the new route after it, without walking back to the queue.
            internal bool Resume(Ride previous)
            {
                var old=previous.current;
                var gate=gates[0];
                if (old==null || old.Start!=gate.Start || old.End!=gate.End ||
                    old.Outward!=gate.Outward || old.Leave!=gate.Leave || old.Stop.Bookings!=gate.Stop.Bookings ||
                    old.Stop.Offset!=gate.Stop.Offset || old.Arrival<=Time.timeAsDouble) return false;
                part=previous.part;
                nextTick=previous.nextTick;
                int skip=gate.Index+part;
                Path.RemoveRange(0,skip);
                foreach (var g in gates) g.Index-=skip;
                var speeds=new Dictionary<int,float>(absolute);
                absolute.Clear();
                foreach (var pair in speeds)
                    if (pair.Key>=skip) absolute.Add(pair.Key-skip,pair.Value);
                if (part==0) absolute[0]=previous.absolute[old.Index];
                current=gate;
                gate.Ticket=old.Ticket;
                gate.Finishing=old.Finishing;
                gate.InLine=old.InLine;
                gate.WaitingPosition=old.WaitingPosition;
                lifts.Schedule(model,gate);
#if PROBE
                gate.Counted=old.Counted;
                lifts.Resumed++;
#endif
                return true;
            }

            internal Ride(Walker walker,ITickService ticks,LiftAnimation lifts)
            {
                this.walker=walker;
                this.ticks=ticks;
                this.lifts=lifts;
                speed=walker.GetComponent<WalkerSpeedManager>();
                model=walker.GetComponent<CharacterModel>();
            }

            internal void Insert(PathCorner entry,PathCorner exit,Vector3 axis,Vector3 outward,Vector3 leave,
                                 LiftAnimation.Landing stop,int walk)
            {
                var a=entry.Position;
                var b=exit.Position;
                int index=Path.Count;
                gates.Add(new Gate{Index=index,Stop=stop,Start=a,End=b,Axis=axis,Outward=outward,Leave=leave});
                // Keep the simulation on accessible road tiles. A position in
                // the shaft can trigger the game's stuck-citizen recovery.
                // Exact binary fractions avoid accumulating coordinate error.
                absolute[index]=.0001f;
                absolute[index+1]=(.5625f-Gate.Threshold)/Circuit.SillSeconds;
                absolute[index+2]=.375f*(float)Circuit.Speed/Mathf.Abs(b.y-a.y);
                absolute[index+4]=(Gate.WalkOff-Gate.Threshold)/Circuit.SillSeconds;
                // Short, positive-speed queue segment wholly on the public road.
                // Its first tick cannot enter the shaft, even at running speed.
                Path.Add(new PathCorner(a+outward*.5625f,.0001f,walk));
                Path.Add(new PathCorner(a+outward*Gate.Threshold,1,entry.GroupId));
                Path.Add(new PathCorner(a+outward*.5625f,1,entry.GroupId));
                Path.Add(new PathCorner(a+outward*.9375f,float.MaxValue,entry.GroupId));
                Path.Add(new PathCorner(b+leave*Gate.Threshold,1,entry.GroupId));
                Path.Add(new PathCorner(b+leave*Gate.WalkOff,1,walk));
                // Keep vanilla end-of-path speed smoothing on the road.
                Path.Add(new PathCorner(b+leave*.7f,1,walk));
                Path.Add(new PathCorner(b+leave*.85f,1,walk));
            }

            internal void Moved(object sender,MovementEventArgs e)
            {
                // PathFollower carries the end time of its last movement tick
                // forward and clamps that start to the current game time.
                nextTick=Math.Min(nextTick,Time.timeAsDouble)+ticks.TickIntervalInSeconds;
                current=null;
                foreach(var gate in gates)
                {
                    int i=gate.Index;
                    if (gate.Passed) continue;
                    bool waiting=i>=0 && e.From.GroupId==Path[i].GroupId && e.From.Position==Path[i].Position;
                    if (!waiting && (double.IsNaN(gate.Due) || e.From.GroupId!=Path[i+2].GroupId ||
                        (e.From.Position!=Path[i+2].Position && (i+1<0 || e.From.Position!=Path[i+1].Position))))
                    {
                        if (!double.IsNaN(gate.Due))
                        {
                            // Simulation is up to one tick ahead of the visible model.
                            // The instantaneous road transition has already happened.
                            gate.Passed=true;
                            gate.Landed=nextTick>=gate.Arrival-.01 ||
                                Mathf.Abs(walker.Transform.position.y-gate.End.y)<.01f;
                        }
                        continue;
                    }
                    current=gate;
                    part=waiting?0:(e.From.Position==Path[i+2].Position?2:1);
                    if (waiting)
                    {
                        if(gate.Ticket==null)
                        {
                            // A segment can finish between path planning and arrival.
                            if (lifts.TryStop(NavigationCoordinateSystem.WorldToGridInt(gate.Start),out var stop))
                                gate.Stop=stop;
                            gate.Ticket=gate.Stop.Bookings.Reserve(gate.Stop.Offset,
                                Math.Abs(gate.End.y-gate.Start.y),Time.timeAsDouble,nextTick);
                            lifts.Schedule(model,gate);
#if PROBE
                            lifts.Waits++;
                            if(lifts.Waits<=4) Debug.Log("[Lift] wait t="+Time.timeAsDouble+
                                " next="+nextTick+" due="+gate.Due+" dt="+ticks.TickIntervalInSeconds);
#endif
                        }
                        var remaining=Vector3.Distance(walker.Transform.position,Path[i+1].Position);
                        absolute[i]=remaining/(float)Math.Max(.0005,gate.Due-nextTick);
                    }
#if PROBE
                    else if (!gate.Counted)
                    {
                        lifts.Boarded++;
                        gate.Counted=true;
                    }
#endif
                }
            }
        }
    }
}
