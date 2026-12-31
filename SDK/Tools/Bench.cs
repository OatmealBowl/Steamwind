using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using Kettle;
using Steamwind;
using LaunchSettings;

// .NET Framework console smoke test. Resolve from the caller's installation.
// There is no game process, live scene, native buoyancy or persistent career.
static class Survey {
    static int Main(string[] paths) {
        try {
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            AppDomain.CurrentDomain.AssemblyResolve += (sender,e) => {
                string name=new AssemblyName(e.Name).Name;
                if (name=="Steamwind") return Assembly.LoadFrom(paths[0]);
                foreach (var folder in new[]{paths[1],paths[2]}) {
                    string path=Path.Combine(folder,name+".dll");
                    if (File.Exists(path)) return Assembly.LoadFrom(path);
                }
                return null;
            };
            Run(paths[3],paths.Skip(4).ToArray());
            return 0;
        } catch(Exception e) {
            Console.Error.WriteLine(e);
            return 1;
        }
    }

    static void Require(bool ok,string label) {
        if (!ok) throw new InvalidDataException(label);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Run(string folder,string[] requiredMounts) {
        string json=File.ReadAllText(Path.Combine(folder,"Launch.json"));
        var entry=FleetRegistry.Load(json,folder);
        var d=entry.Definition;
        bool duplicate=false;
        try { FleetRegistry.Load(json,folder); }
        catch (InvalidOperationException) { duplicate=true; }
        Require(duplicate,"Duplicate registration was accepted");
        Require(d.Probes.Length>=4 && Outfit.Waterplane>0 && Outfit.Waterplane<=d.Length*d.Beam,
                "Check waterplane and probes");
        Require(requiredMounts.Length>0,"Supply the required mount IDs after the plugin directory");
        foreach (string socket in requiredMounts)
            Require(d.Mounts.Any(m=>m.Id==socket),"Missing mount "+socket);
        var p=entry.Commission(Outfit.InitialCoal,Outfit.InitialFeed);
        var start=p.Snapshot;
        double wet=d.Lightship+start.Bunker+start.Feed+start.Water;
        Console.WriteLine($"Offline {entry.Key}   wet {wet:F1} kg   fresh-water volume {wet/1000:F3} m3");
        Console.WriteLine($"Constant-area estimate {wet/(1000*Outfit.Waterplane):F3} m immersion, extra 100 kg gives {100/(1000*Outfit.Waterplane):F4} m.");
        double kW=d.Boiler.BurnRate*d.Boiler.HeatingValue*d.Boiler.Efficiency;
        Console.WriteLine($"Nominal heat {kW:F1} kW before losses. Bunker at nominal burn {start.Bunker/d.Boiler.BurnRate:F0} s.");
        int charges=(int)Math.Min(6,Math.Floor(Math.Min(start.Bunker,d.Boiler.Box)/d.Boiler.Scoop));
        for(int n=0;n<charges;n++)
            Require(p.Command(ActionKey.Scoop)&&p.Command(ActionKey.Deposit),"Check coal stores");
        Require(p.Command(ActionKey.Pump)&&p.Command(ActionKey.Damper,1)&&p.Command(ActionKey.Light),
                "Check hand-feed space, grate and water");
        double goal=.8*d.Boiler.Normal;
        while (p.Pressure<goal && p.Snapshot.Time<600) p.Advance(.1);
        Require(p.Pressure>=goal,"Insufficient pressure within 600 s");
        Console.WriteLine($"Cold to {p.Pressure:F2} bar in {p.Snapshot.Time:F1} s with {charges} charges");
        Require(p.Command(ActionKey.Arm)&&p.Command(ActionKey.Gear,1)&&p.Command(ActionKey.Throttle,.75),
                "Check arm, neutral and shaft rest");
        var timer=Stopwatch.StartNew();
        double newtonSeconds=0;
        for(int i=0;i<1000;i++) {
            var r=p.Advance(.02,1.5);
            Require(r.Remaining==0,"Step exceeds the integration allowance");
            newtonSeconds+=r.Thrust*r.Elapsed;
        }
        timer.Stop();
        p.Validate();
        var s=p.Snapshot;
        Require(s.Work>0 && newtonSeconds>0,"Check shaft direction and screw load");
        Console.WriteLine($"20 s against 1.5 m/s inflow   mean thrust {newtonSeconds/20:F1} N   end {s.Rpm:F1} RPM   fuel burnt {s.Burnt:F3} kg overall");
        Console.WriteLine($"1000 model calls {timer.Elapsed.TotalMilliseconds:F2} ms. No rendering or physics.");
        p.Command(ActionKey.Cut);
        string record=p.Save();
        var cold=Plant.Restore(d.Boiler,record);
        Require(cold.MatchesRecord(record)&&!cold.Snapshot.Armed,"Journal round trip failed");
        const string prefix="SDK/ENGINE/1\n";
        string wrapped=Journal.Seal(prefix+record);
        Require(Journal.TryOpen(wrapped,prefix,out string plain)&&plain==prefix+record,"Checksum mismatch");
        Require(!Journal.TryOpen(wrapped+"!",prefix,out plain),"Changed record accepted");
        // Use a separate restored copy so the horn test cannot alter the duty figures.
        if (cold.Pressure>=d.Boiler.Minimum && !cold.Snapshot.Trip) {
            var before=cold.Snapshot;
            double kg=cold.Whistle(.1);
            Require(kg>0 && Math.Abs(before.Steam-cold.Snapshot.Steam-kg)<1e-9 &&
                    cold.Snapshot.Work==before.Work,"Whistle steam ledger");
            cold.Validate();
            Console.WriteLine($"Whistle test on a copy: {kg*1000:F2} g in 0.1 s with admission isolated.");
        }
        CheckMains(d.Boiler);
        var twin=new SampleVessel.EngineeringWatch("example.check/twin",d.Boiler);
        var station=twin.Station;
        Require(station.Read(0).Id=="port" && station.Read(1).Id=="starboard"
            && station.Recipes[0].Available(station)
            && (station.Read(1).Equipment&Equipment.Mechanical)==0,"Watch equipment and preset");
        Require(!station.TryOrder(0,EngineeringCommand.Ignite),"Out-of-step call");
        twin.Step(true,false,false,.02,0,1);
        var reload=new SampleVessel.EngineeringWatch(station.Key,d.Boiler,twin.Plant.Save());
        Require(reload.Station.HeldByOperator && !reload.Plant.Shaft(0).Armed,"Watch isolation");
        Console.WriteLine("PASS engineering equipment, optional preset and isolated watch restart");
        Console.WriteLine("PASS registration, mounts, warmup, load, restart record and two-shaft bench");
    }

    static void CheckMains(Spec calibration) {
        var boilers=new[]{new BoilerNode {
            Id="a",Header="main",Spec=calibration,MaxFlow=.08,Coal=Outfit.InitialCoal,Feed=Outfit.InitialFeed
        }};
        var engines=new[]{
            new EngineNode{Id="port",Header="main",Spec=calibration},
            new EngineNode{Id="starboard",Header="main",Spec=calibration}
        };
        var net=new MachineryNetwork(boilers,engines);
        int total=(int)Math.Min(6,Math.Floor(Math.Min(Outfit.InitialCoal,calibration.Box)/calibration.Scoop));
        for(int i=0;i<total;i++){
            Require(net.Fire(0,ActionKey.Scoop)&&net.Fire(0,ActionKey.Deposit),"Header coal");
        }
        net.Fire(0,ActionKey.Damper,1);
        net.Fire(0,ActionKey.Light);
        for(int n=0;n<600 && net.Pressure(0)<calibration.Normal*.8;n++) net.Advance(1);
        for(int i=0;i<engines.Length;i++){
            net.Boundary(i,0,1);
            net.Drive(i,ActionKey.Arm);
            net.Drive(i,ActionKey.Gear,i==0?1:-1);
            net.Drive(i,ActionKey.Throttle,.5);
        }
        net.Advance(5);
        Require(net.Gauge(0).Thrust>0 && net.Gauge(1).Thrust<0,"Independent shaft directions");
        net.Isolate(0,true);
        const string key="test.twin/1";
        string raw=TwinDriver.Stage(net,key);
        var restored=TwinDriver.Open(boilers,engines,key,true,raw);
        Require(restored.Isolated(0),"Header isolation was lost");
        for(int i=0;i<2;i++) {
            Require(!restored.Shaft(i).Armed && restored.Shaft(i).Gear==0 &&
                    restored.Shaft(i).Work==net.Shaft(i).Work,"Unsafe twin restart");
        }
        Require(TwinDriver.Open(boilers,engines,key,false,null)==null,"Unexpected twin");
        bool rejected=false;
        try { TwinDriver.Open(boilers,engines,key,false,raw); }
        catch (InvalidDataException) { rejected=true; }
        Require(rejected,"Orphaned machinery accepted");
        rejected=false;
        try { TwinDriver.Open(boilers,engines,"test.other/1",true,raw); }
        catch (InvalidDataException) { rejected=true; }
        Require(rejected,"Twin identity mismatch");
        restored.Advance(.02);
        restored.Validate();
    }
}
