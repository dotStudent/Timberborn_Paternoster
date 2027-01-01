# No game process required. Compile the same geometry and clock as the mod.
$ErrorActionPreference = 'Stop'
$geometry = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'Circuit.cs')
$checks = @'
namespace Andi.Paternoster
{
    public static class CircuitChecks
    {
        private static void Equal(double a,double b,string test)
        {
            if (double.IsNaN(a+b) || Math.Abs(a-b)>1e-7)
                throw new Exception(test+" expected "+b+" got "+a);
        }

        private static void CheckBookings()
        {
            var c=new Circuit(3);
            foreach(int lane in new[]{0,1})
            {
                double start=c.At(lane,lane==0?0:3);
                var book=new CabinBookings(c);
                var group=new CabinBookings.Ticket[9];
                for(int i=0;i<group.Length;i++)
                {
                    var t=group[i]=book.Reserve(start,3,100,100.6);
                    Equal(t.Pass,group[0].Pass+i/4,"FIFO group");
                    Equal(t.Seat,i%4,"2x2 seat");
                    Equal(c.Error(start,t.Board),0,"Cabin at gate");
                    Equal(c.Error(start+3,t.Exit),0,"Cabin at exit");
                }
                book.Release(group[8]);
                var replacement=book.Reserve(start,2,100,100.6);
                Equal(replacement.Pass,group[8].Pass,"Freed reservation");
                Equal(replacement.Seat,group[8].Seat,"Freed seat");
                // Three riders stay on, one leaves at the next landing.
                book=new CabinBookings(c);
                for(int i=0;i<4;i++) group[i]=book.Reserve(start,i==2?1:3,100,100.6);
                var atNext=book.Reserve(start+1,2,100,100.6+1/Circuit.Speed);
                Equal(atNext.Pass,group[0].Pass,"Through car");
                Equal(atNext.Seat,2,"Alighting seat only");
                Equal(atNext.Board,group[2].Exit,"Direct transfer");
                var spill=book.Reserve(start+1,1,100,100.6+1/Circuit.Speed);
                Equal(spill.Pass,atNext.Pass+1,"Full car skipped");
                // Four requests from a downstream stop already cover the
                // second section. A short ride must not jump the line.
                book=new CabinBookings(c);
                for(int i=0;i<4;i++) book.Reserve(start+1,2,100,100.6+1/Circuit.Speed);
                var first=book.Reserve(start,3,100,100.6);
                var second=book.Reserve(start,1,100,100.6);
                Equal(first.Pass,atNext.Pass+1,"Later stop protected");
                Equal(second.Pass,first.Pass,"No overtaking");
                var fresh=book.Reserve(start,3,200,200.6);
                Equal(fresh.Seat,0,"Old bookings expire");
            }
        }

        public static string Run()
        {
            CheckBookings();
            int frames=0,rides=0;
            foreach(int rise in new[]{1,2,3,6,9,16,28})
            {
                var c=new Circuit(rise);
                if (c.Pitch<Circuit.MinimumPitch) throw new Exception("Cabins too close");
                foreach(double rate in new[]{0,1,2,3,7})
                {
                    double time=36000;
                    for(int n=0;n<600;n++)
                    {
                        double dt=rate/(n%5==0?24:60.0);
                        for(int i=0;i<c.Count;i++)
                        {
                            double s=c.Phase(i,time), next=c.Phase((i+1)%c.Count,time);
                            Equal(next-s+(next<s?c.Length:0),c.Pitch,"Pitch");
                            double end=c.Phase(i,time+dt);
                            Equal(end-s+(end<s?c.Length:0),dt*Circuit.Speed,"Belt travel");
                            c.Position(s,out var x,out var y);
                            c.Position(end,out var a,out var b);
                            var d=Math.Sqrt((a-x)*(a-x)+(b-y)*(b-y));
                            if(d>dt*Circuit.Speed+1e-7 || (d==0 && dt>0)) throw new Exception("Jump or stop");
                            if(x<0 || x>1 || y-.065<-.992 || y+.313>rise+2) throw new Exception("Cabin bounds");
                            c.Position(c.LinkPhase(i*c.LinksPerCar,time),out var pinX,out var pinY);
                            Equal(pinX,x,"Pin X"); Equal(pinY,y,"Pin Y");
                            if(pinX-Circuit.PinX-.03<-.5 || pinX+Circuit.PinX+.03>1.5 ||
                               pinY+Circuit.PinLow-.03< -1 || pinY+Circuit.PinHigh+.03>rise+2 ||
                               Circuit.PinZ+.027>.5) throw new Exception("Chain bounds");
                            if (x>.0001 && x<.9999 && y>=0 && y<=rise) throw new Exception("Passenger crossover");
                            frames++;
                        }
                        time+=dt;
                    }
                }

                for(int lane=0;lane<2;lane++)
                for(int start=0;start<=rise;start++)
                for(int stop=start+(lane==0?1:-1);stop>=0 && stop<=rise;stop+=lane==0?1:-1)
                for(int sample=0;sample<60;sample++)
                {
                    double now=sample*1234.56789;
                    double s=c.At(lane,start);
                    double due=c.NextPass(s,now);
                    if(due<now || due-now>c.Pitch/Circuit.Speed+.025001) throw new Exception("Unbounded wait");
                    Equal(c.NextPass(s,now),due,"Shared boarding");
                    int car=-1;
                    for(int i=0;i<c.Count;i++)
                        if(Math.Abs(c.Phase(i,due)-s)<1e-7) car=i;
                    if(car<0) throw new Exception("No deck at gate");
                    for(int k=0;k<=20;k++)
                    {
                        double h=start+(stop-start)*k/20.0;
                        double t=due+Math.Abs(h-start)/Circuit.Speed;
                        c.Position(c.Phase(car,t),out var x,out var y);
                        Equal(x,lane,"Wrong shaft"); Equal(y,h,"Foot height");
                        Equal(c.Error(c.At(lane,h),t),0,"Phase");
                    }
                    rides++;
                }
            }
            return "PASS 4+4+1, FIFO, transfers, cancellation, "+frames+" cabin steps, "+rides+" boarding and exit schedules. "+
                Capacity(0.6)+", "+Capacity(1.2)+", "+FourLifts();
        }

        private static string FourLifts()
        {
            // Same initial phase on identical towers. Each gets 25 riders
            // per floor. Vary initial phase and the order of the three floors.
            var c=new Circuit(3);
            double slowest=0;
            for(int phase=0;phase<100;phase++)
            for(int order=0;order<3;order++)
            {
                var lifts=new[]{new CabinBookings(c),new CabinBookings(c),new CabinBookings(c),new CabinBookings(c)};
                double start=phase/100.0*c.Pitch/Circuit.Speed;
                for(int i=0;i<75;i++)
                {
                    int floor=order==0?3-i/25:order==1?1+i/25:3-i%3;
                    foreach(var tower in lifts)
                    {
                        var t=tower.Reserve(c.At(1,floor),floor,start,start+1.2);
                        slowest=Math.Max(slowest,(t.Exit+Circuit.SillSeconds-start)/3.4);
                    }
                }
            }
            if(slowest>10) throw new Exception("Capacity target missed at "+slowest);
            return "4 lifts x 75 riders, longest modeled time "+slowest.ToString("F3")+" s";
        }

        private static string Capacity(double lead)
        {
            // Three departure floors and a separate exit. All cars pass
            // floor 1. Only a subset can also collect at floors 2 and 3.
            var c=new Circuit(3);
            double seconds=10*(1+(7-1)*.4);
            int minimum=int.MaxValue,maximum=0,worst=0;
            for(int i=0;i<1000;i++)
            {
                double start=i/1000.0*c.Pitch/Circuit.Speed;
                for(int h=1;h<=3;h++)
                {
                    double board=c.NextPass(c.At(1,h),start+lead+Circuit.GatherSeconds+
                        Circuit.ApproachSeconds+Circuit.SillSeconds);
                    double first=board+h/Circuit.Speed+Circuit.SillSeconds;
                    int count=1+(int)Math.Floor((start+seconds-first)*Circuit.Speed/c.Pitch);
                    if(h==1) { minimum=Math.Min(minimum,count); maximum=Math.Max(maximum,count); }
                    worst=Math.Max(worst,(int)Math.Ceiling(100.0*(4-h)/count));
                }
            }
            return "lead="+lead+" arrivals="+minimum+".."+maximum+" capacity="+worst;
        }
    }
}
'@
Add-Type -TypeDefinition ($geometry + [Environment]::NewLine + $checks)
[Andi.Paternoster.CircuitChecks]::Run()
