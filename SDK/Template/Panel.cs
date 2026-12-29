using System;
using Kettle;
using Steamwind;
using UnityEngine;
using static Launches.__ASSEMBLY__.Parts;

namespace Launches.__ASSEMBLY__ {

// Leave the native purchase notice, hover outline and input dispatcher intact.
// Button names and Action values are stable so a separate trial can find them.
public enum Order { Coal, Air, Light, Feed, Arm, Gear, Steam, Cut, Tiller }
public sealed class LaunchButton : GoPointerButton {
    public Order Action { get; private set; }
    Panel owner;
    public override void OnActivate() { Press(false); }
    public override void OnAltActivate() { Press(true); }
    public bool Press(bool secondary = false) {
        return owner && owner.Apply(Action,secondary);
    }
    internal static void Bind(Transform part, Panel panel, Order order, string hint) {
        var hit = part.GetComponent<Collider>();
        hit.isTrigger = true;
        hit.enabled = true;
        var button = part.gameObject.AddComponent<LaunchButton>();
        button.owner = panel;
        button.Action = order;
        button.lookText = hint;
        button.description = "";
    }
}

public sealed partial class Panel : MonoBehaviour {
    // Optional instrument bindings. Eider implements these in Survey.cs.
    partial void FitInstruments(Parts parts);
    partial void TurnShaft(float degrees);
    partial void ReadInstruments(State state);

    SteamLaunch boat;
    TextMesh readout;
    Transform needle, screw, tiller;
    float helm, refresh;
    double range;

    internal static void Fit(SteamLaunch ship, Parts parts) {
        var panel = ship.Hull.Model.gameObject.AddComponent<Panel>();
        panel.boat = ship;
        panel.range = ship.Registration.Definition.Boiler.Open + 1;
        var baseplate = ship.Mount("controls");
        Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        parts.Block(baseplate,"Pedestal",V(0,-.34f,.04f),V(.17f,.68f,.18f),Wood);
        parts.Block(baseplate,"Control board",V(0,.08f,0),V(.92f,.52f,.09f),Iron);
        void Button(Order id,int column,int row,string tint,string text) {
            float x=(column-1.5f)*.214f, y=.047f-row*.145f;
            var key=parts.Block(baseplate,id.ToString(),V(x,y,-.082f),V(.18f,.106f,.065f),tint);
            LaunchButton.Bind(key,panel,id,text);
            Parts.Label(baseplate,V(x,y,-.118f),.36f).text=id.ToString().ToUpperInvariant();
        }
        Button(Order.Coal,0,0,Wood,"Charge coal");
        Button(Order.Air,1,0,Green,"Draught  + / -");
        Button(Order.Light,2,0,Red,"Light fire");
        Button(Order.Feed,3,0,Green,"Hand pump");
        Button(Order.Arm,0,1,Green,"Arm admission");
        Button(Order.Gear,1,1,Wood,"Ahead / astern via neutral");
        Button(Order.Steam,2,1,Green,"Regulator  + / -");
        Button(Order.Cut,3,1,Red,"Isolate engine");
        parts.Block(baseplate,"Dial",V(-.33f,.22f,-.05f),V(.188f,.011f,.188f),Brass,true)
            .localRotation=Quaternion.Euler(90,0,0);
        panel.needle=NativeHull.Node(baseplate,"Pressure",V(-.33f,.22f,-.064f));
        parts.Block(panel.needle,"Pointer",V(0,.037f,0),V(.012f,.081f,.008f),Iron);
        panel.readout=Parts.Label(baseplate,V(.096f,.224f,-.051f),.327f);
        panel.screw=ship.Mount("screw");
        parts.Block(panel.screw,"Boss",Vector3.zero,V(.074f,.27f,.074f),Brass,true)
            .localRotation=Quaternion.Euler(90,0,0);
        for (int n=0;n<3;n++) {
            Transform hub=NativeHull.Node(panel.screw,"Hub",Vector3.zero);
            hub.localRotation=Quaternion.Euler(0,0,120*n);
            parts.Block(hub,"Vane",V(0,.106f,0),V(.089f,.171f,.027f),Brass)
                .localRotation=Quaternion.Euler(0,29,0);
        }
        panel.tiller=ship.Mount("tiller");
        parts.Block(panel.tiller,"Stock",V(0,-.55f,0),V(.07f,1.14f,.07f),Iron,true);
        parts.Block(panel.tiller,"Rudder",V(0,-1.11f,-.36f),V(.045f,.41f,.44f),Wood);
        var bar=parts.Block(panel.tiller,"Tiller",V(0,0,.47f),V(.085f,.085f,1.06f),Wood);
        LaunchButton.Bind(bar,panel,Order.Tiller,"Steer port / starboard");
        panel.FitInstruments(parts);
    }

    internal bool Apply(Order order,bool secondary) {
        if (!boat || !boat.CanDrive) return false;
        var p=boat.Plant;
        State now=p.Snapshot;
        double step=secondary ? -.25 : .25;
        double Adjust(double value) => Math.Min(1,Math.Max(0,value+step));
        switch (order) {
            case Order.Coal:
                if (now.Shovel==0 && !p.Command(ActionKey.Scoop)) return false;
                bool moved=p.Command(ActionKey.Deposit);
                if (p.Snapshot.Shovel>0) p.Command(ActionKey.Return);
                return moved;
            case Order.Air:   return p.Command(ActionKey.Damper,Adjust(now.Damper));
            case Order.Light: return p.Command(ActionKey.Light);
            case Order.Feed:  return p.Command(ActionKey.Pump);
            case Order.Arm:   return p.Command(ActionKey.Arm);
            case Order.Gear:  return p.Command(ActionKey.Gear,now.Gear!=0 ? 0 : secondary ? -1 : 1);
            case Order.Steam: return p.Command(ActionKey.Throttle,Adjust(now.Throttle));
            case Order.Cut:   return p.Command(ActionKey.Cut);
            case Order.Tiller:
                helm=Mathf.Clamp(helm+(float)step,-1,1);
                return true;
            default: return false;
        }
    }

    void FixedUpdate() {
        if (!boat || !boat.Ready) return;
        float step=Time.fixedDeltaTime;
        float degrees=(float)boat.Plant.Snapshot.Omega*step*Mathf.Rad2Deg;
        screw.Rotate(Vector3.forward,degrees);
        TurnShaft(degrees);
        tiller.localRotation=Quaternion.Euler(0,helm*30,0);
        if (!boat.CanDrive) return;
        var h=boat.Hull;
        if (h.Body.isKinematic) return;
        var centre=tiller.TransformPoint(new Vector3(0,-1.11f,-.36f));
        // Small-angle lift approximation. A 0.18 m² immersed blade at 30°
        // uses a coefficient of 0.9. The model omits prop wash and ventilation.
        float speed=Vector3.Dot(h.Body.GetPointVelocity(centre),h.Model.forward);
        float load=.5f*1000f*.18f*.9f*helm*speed*Mathf.Abs(speed);
        h.Body.AddForceAtPosition(h.Model.right*load,centre);
    }

    void LateUpdate() {
        if (!boat || !boat.Ready || Time.time<refresh) return;
        refresh=Time.time+.2f;
        var p=boat.Plant;
        var x=p.Snapshot;
        ReadInstruments(x);
        needle.localRotation=Quaternion.Euler(0,0,125-250*Mathf.Clamp01((float)(p.Pressure/range)));
        string gear=!x.Armed?"OFF":x.Gear==0?"N":x.Gear>0?"F":"R";
        readout.text=$"{p.Pressure:F1} bar   {x.Rpm:F0} RPM   {gear} {x.Throttle:P0}\n" +
            $"Air {x.Damper:P0}   Bed {x.Bed:F1}   Coal {x.Bunker:F1}\n" +
            $"Water {x.Water:F1}   Feed {x.Feed:F1}   {(x.Trip?"TRIP":x.Lit?"LIT":"OUT")}";
    }
}

}
