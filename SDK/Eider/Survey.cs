using Kettle;
using Steamwind;
using UnityEngine;
using static Launches.__ASSEMBLY__.Parts;

namespace Launches.__ASSEMBLY__ {

// Sample the host and share its shaft angle. Never advance the plant here.
public sealed partial class Panel {
    TextMesh instrument;
    Transform wheel;

    partial void FitInstruments(Parts parts) {
        Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        var head=boat.Mount("instrument");
        parts.Block(head,"Brass bezel",V(0,0,0),V(.91f,.197f,.084f),Brass);
        parts.Block(head,"Dynamometer",V(0,0,-.041f),V(.884f,.171f,.017f),Iron);
        instrument=Parts.Label(head,V(0,0,-.055f),.36f);
        wheel=NativeHull.Node(boat.Mount("cylinder"),"Flywheel",V(-.115f,.36f,0));
        parts.Block(wheel,"Crank disc",Vector3.zero,V(.394f,.082f,.394f),Wood,true)
            .localRotation=Quaternion.Euler(90,0,0);
        parts.Block(wheel,"Crank pin",V(.12f,0,.059f),V(.061f,.072f,.061f),Brass,true)
            .localRotation=Quaternion.Euler(90,0,0);
        parts.Block(tiller,"Rudder strap",V(0,-1.025f,-.10f),V(.067f,.047f,.255f),Iron);
    }

    partial void TurnShaft(float degrees) => wheel.Rotate(Vector3.forward,degrees);

    partial void ReadInstruments(State state) {
        string rudder=helm==0?"MID":(helm>0?"P":"S")+Mathf.Abs(helm*30).ToString("0.0");
        float speed=Vector3.Dot(boat.Hull.Body.velocity,boat.Hull.Model.forward);
        instrument.text=$"SCREW {boat.Force:F0} N   HELM {rudder}\nLOG {speed:F2} m/s   WORK {state.Work:F0} kJ";
    }
}

}
