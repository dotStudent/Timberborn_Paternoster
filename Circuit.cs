using System;
using System.Collections.Generic;

namespace Andi.Paternoster
{
    // Distances are measured along the belt, starting below the up shaft.
    // One clock and one pitch for the entire stack, including both returns.
    internal readonly struct Circuit
    {
        internal const double Speed=1.15;
        internal const double Bottom=-.425;
        internal const double TopClearance=1.14;
        internal const float PinX=.385f,PinZ=.45f;
        internal const float PinHigh=-.022f,PinLow=-.043f;
        internal const double Arc=Math.PI/2;
        internal const double MinimumPitch=1.65;
        // The fixed 0.08-block sill spans local depth 0.42 through 0.50.
        internal const float DeckEdge=.42f;
        internal const float SillSeconds=.04f;
        // Allow arriving passengers to gather on the road and walk up to
        // the sill together. Missing this window means taking the next car.
        internal const double GatherSeconds=.26;
        internal const double ApproachSeconds=.36;
        internal readonly double Top, Straight, Length, Pitch;
        internal readonly int Count,LinksPerCar;
        internal int LinkCount => Count*LinksPerCar;

        internal Circuit(int rise)
        {
            Top=rise+TopClearance;
            Straight=Top-Bottom;
            Length=2*(Straight+Arc);
            Count=Math.Max(2,(int)Math.Floor(Length/MinimumPitch));
            Pitch=Length/Count;
            // A cabin pin always replaces a joint, including on the curves.
            LinksPerCar=(int)Math.Round(Pitch/.16);
        }

        private static double Wrap(double s,double length) => s-length*Math.Floor(s/length);
        internal double At(int lane,double height) =>
            lane==0 ? height-Bottom : Straight+Arc+Top-height;
        internal double Phase(int index,double time) => Wrap(time*Speed+index*Pitch,Length);
        internal double LinkPhase(int index,double time) =>
            Wrap(time*Speed+index*(Pitch/LinksPerCar),Length);
        internal double NextPass(double stop,double time)
        {
            double earliest=time+.025;
            return earliest+Wrap(stop-earliest*Speed,Pitch)/Speed;
        }
        internal double Error(double stop,double time) => Wrap(time*Speed-stop+Pitch/2,Pitch)-Pitch/2;

        internal void Position(double s,out double x,out double y)
        {
            if (s<Straight) { x=0; y=Bottom+s; return; }
            s-=Straight;
            if (s<Arc) { x=.5-.5*Math.Cos(2*s); y=Top+.5*Math.Sin(2*s); return; }
            s-=Arc;
            if (s<Straight) { x=1; y=Top-s; return; }
            s-=Straight;
            x=.5+.5*Math.Cos(2*s);
            y=Bottom-.5*Math.Sin(2*s);
        }
    }

    // Shared by every landing on one belt. A pass identifies a physical
    // cabin on one revolution, independent of the boarding floor.
    internal sealed class CabinBookings
    {
        internal const int Capacity=4;
        internal sealed class Ticket
        {
            internal readonly long Pass,Order;
            internal readonly int Seat;
            internal readonly double Start,End,Board,Exit;
            internal Ticket(long pass,long order,int seat,double start,double end,double board)
            {
                Pass=pass;
                Order=order;
                Seat=seat;
                Start=start;
                End=end;
                Board=board;
                Exit=board+(end-start)/Circuit.Speed;
            }
        }

        private readonly Circuit track;
        private readonly List<Ticket> active=new List<Ticket>();
        private long sequence;
        internal CabinBookings(Circuit track) { this.track=track; }

        internal Ticket Reserve(double start,double distance,double now,double ready)
        {
            double end=start+distance;
            double first=track.NextPass(start,ready+Circuit.GatherSeconds+
                Circuit.ApproachSeconds+Circuit.SillSeconds);
            long pass=(long)Math.Round((first*Circuit.Speed-start)/track.Pitch);
            lock (active)
            {
                // FIFO is local to the landing. Even a short ride cannot
                // bypass a previous request for a longer trip.
                for(int i=active.Count-1;i>=0;i--)
                {
                    var ticket=active[i];
                    if (ticket.Exit<=now) active.RemoveAt(i);
                    else if (ticket.Start==start) pass=Math.Max(pass,ticket.Pass);
                }
                for(;;pass++)
                {
                    int occupied=0;
                    foreach(var ticket in active)
                    {
                        // Half-open intervals: a seat becomes free at the
                        // exact landing where its owner steps off.
                        if (ticket.Pass==pass && start<ticket.End-1e-7 && ticket.Start<end-1e-7)
                            occupied|=1<<ticket.Seat;
                    }
                    for(int seat=0;seat<Capacity;seat++)
                    {
                        if ((occupied&(1<<seat))!=0) continue;
                        var result=new Ticket(pass,++sequence,seat,start,end,
                            (start+pass*track.Pitch)/Circuit.Speed);
                        active.Add(result);
                        return result;
                    }
                }
            }
        }

        internal void Release(Ticket ticket)
        {
            lock (active) active.Remove(ticket);
        }
    }
}
