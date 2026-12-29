using System;
using System.IO;
using UnityEngine;
using Steamwind;
using Kettle;

namespace LaunchSettings {

// Optional custom host fragment. Call only for one boiler and two stock shafts,
// port first. The caller owns hull construction, lifecycle and water samples.
internal static class TwinDriver {
    static string Header(string key) => "TWIN/1 "+key+"\n";
    public static string Stage(MachineryNetwork net,string key) {
        return Journal.Seal(Header(key)+net.Save());
    }
    public static MachineryNetwork Open(BoilerNode[] b, EngineNode[] e,
                                        string key, bool owned, string raw) {
        if (b.Length!=1 || e.Length!=2)
            throw new ArgumentException("One boiler, two shafts required");
        if (!owned) {
            if (raw!=null) throw new InvalidDataException("Orphaned twin machinery");
            return null;
        }
        string header=Header(key);
        if (!Journal.TryOpen(raw,header,out string checkedBody))
            throw new InvalidDataException("Restore a matching career and vessel");
        var net=MachineryNetwork.Restore(b,e,checkedBody.Substring(header.Length));
        Cut(net); // never resume under power
        return net;
    }

    public static void Cut(MachineryNetwork net) {
        net.Drive(0,ActionKey.Cut);
        net.Drive(1,ActionKey.Cut);
    }

    // Resolve both boundaries before spending any fuel or submitting force.
    // Axes point ahead. flow is the local water velocity in world m/s.
    static void Boundary(MachineryNetwork net,int i,Rigidbody body,
                         Transform screw,Vector3 flow,float wet) {
        float speed=Vector3.Dot(body.GetPointVelocity(screw.position)-flow,screw.forward);
        net.Boundary(i,speed,wet);
    }
    public static void Step(MachineryNetwork net,Rigidbody body,float dt,
                            bool frameReady,bool canDrive,
                            Transform port,Vector3 portFlow,float portWet,
                            Transform starboard,Vector3 starboardFlow,float starboardWet) {
        if (!canDrive || net.Boiler(0).Trip) Cut(net);
        if (!frameReady || !body || body.isKinematic) return;
        if (!port || !starboard || port==starboard) {
            Cut(net);
            throw new InvalidOperationException("Missing port or starboard point");
        }
        try {
            Boundary(net,0,body,port,portFlow,portWet);
            Boundary(net,1,body,starboard,starboardFlow,starboardWet);
            net.Advance(dt);
            if (net.Boiler(0).Trip) { Cut(net); return; }
            if (!canDrive) return;
            // Gauge.Thrust is signed mean N for the step. Unity integrates
            // ForceMode.Force over dt. Do not multiply by time a second time.
            body.AddForceAtPosition(port.forward*(float)net.Gauge(0).Thrust,
                                    port.position,ForceMode.Force);
            body.AddForceAtPosition(starboard.forward*(float)net.Gauge(1).Thrust,
                                    starboard.position,ForceMode.Force);
        } catch {
            Cut(net);
            throw; // caller must latch a fault and prevent further ticks and saves
        }
    }
}

}
