using Steamwind;
using UnityEngine;
using static Launches.__ASSEMBLY__.Parts;

namespace Launches.__ASSEMBLY__ {

// TV-01, a 7.5 m open launch. The sections below are local half-breadths.
// This optional example uses no textures, library models or proprietary prefabs.
internal static class Hull {
    public static void Fit(SteamLaunch ship,Parts p) {
        Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        var model=ship.Hull.Model;
        float[] station={-3.75f,-3.10f,-2.40f,-1.35f,.72f,1.71f,2.62f,3.38f,3.75f};
        float[] half={.48f,.72f,.88f,.986f,.986f,.914f,.69f,.25f,.015f};
        for(int n=1;n<station.Length;n++) {
            float aft=station[n-1],front=station[n];
            foreach(float side in new[]{-1,1}) {
                Vector3 A(float y)=>V(side*half[n-1],y,aft);
                Vector3 B(float y)=>V(side*half[n],y,front);
                p.Beam(model,"Topsides",A(.18f),B(.18f),.10f,.69f,Green);
                p.Beam(model,"Sheer",A(.52f),B(.52f),.11f,.058f,Cream);
                p.Beam(model,"Coaming",A(.602f),B(.602f),.10f,.11f,Wood);
                p.Beam(model,"Cap rail",A(.68f),B(.68f),.128f,.053f,Pine);
            }
            const int courses=4;
            for(int i=0;i<courses;i++) {
                float t=(i+.5f)/courses;
                var at=V(0,.334f,Mathf.Lerp(aft,front,t));
                p.Block(model,"Boards",at,V(2*Mathf.Lerp(half[n-1],half[n],t),.092f,(front-aft)/courses),
                    i%2==0?Pine:"C08B50");
            }
        }
        p.Block(model,"Transom",V(0,.262f,-3.705f),V(.974f,.87f,.080f),Green);
        p.Block(model,"Bottom",V(0,-.124f,-.075f),V(1.465f,.112f,6.15f),Wood);
        p.Block(model,"Shaft log",V(0,-.25f,-.15f),V(.135f,.31f,5.97f),Wood);
        p.Block(model,"Stern tube",V(0,-.315f,-3.04f),V(.075f,.44f,.075f),Iron,true)
            .localRotation=Quaternion.Euler(90,0,0);
        p.Block(model,"Thwart",V(0,.63f,1.94f),V(1.7f,.086f,.36f),Wood);
        ship.Box("Sole",V(0,.30f,0),V(1.68f,.16f,5.6f));
        ship.Box("Forepeak",V(0,.30f,3.10f),V(.64f,.16f,.6f));
        ship.Box("Aft",V(0,.30f,-3.10f),V(1.04f,.16f,.6f));
        foreach(int side in new[]{-1,1}) ship.Box("Rail",V(side*.965f,.48f,0),V(.104f,.41f,4.0f));

        var heater=ship.Mount("vertical");
        p.Block(heater,"Shell",V(0,.53f,0),V(.78f,1.06f,.78f),Iron,true);
        foreach(float height in new[]{.08f,.83f,1.056f})
            p.Block(heater,"Band",V(0,height,0),V(.81f,.032f,.81f),Brass,true);
        p.Block(heater,"Smokepipe",V(0,1.78f,0),V(.21f,1.50f,.21f),Iron,true);
        p.Block(heater,"Lip",V(0,2.52f,0),V(.25f,.069f,.25f),Brass,true);
        p.Block(heater,"Grate",V(.38f,.18f,0),V(.06f,.204f,.25f),Red);
        ship.Box("Boiler",heater.localPosition+V(0,.53f,0),V(.72f,1.06f,.72f));
        var engine=ship.Mount("cylinder");
        p.Block(engine,"Single cylinder",V(0,.32f,0),V(.38f,.64f,.38f),Green,true);
        p.Block(engine,"Head",V(0,.659f,0),V(.426f,.041f,.426f),Brass,true);
        p.Block(engine,"Main",V(.16f,.606f,.423f),V(.067f,.067f,.84f),Brass);
        ship.Box("Cylinder",engine.localPosition+V(0,.32f,0),V(.36f,.64f,.36f));
    }
}

}
