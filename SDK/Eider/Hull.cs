using Steamwind;
using UnityEngine;
using static Launches.__ASSEMBLY__.Parts;

namespace Launches.__ASSEMBLY__ {

// A narrow water channel between the floats houses the single centre screw.
// The loaded waterline lies near the middle of the cream boot stripe.
internal static class Hull {
    const string Navy="204259", Copper="A3462A", Ochre="DF9E40", Oak="AA6C39";
    static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);

    public static void Fit(SteamLaunch ship, Parts p) {
        Transform hull=ship.Hull.Model;
        void Solid(string name, Vector3 at, Vector3 size, string color) {
            p.Block(hull,name,at,size,color);
            ship.Box(name+" contact",at,size);
        }
        // Flush deck across the tunnel. Visual planks share a single walk surface.
        ship.Box("Bridge deck",V(0,.30f,0),V(2.34f,.16f,6.04f));
        p.Block(hull,"Deck beams",V(0,.283f,0),V(2.34f,.126f,6.04f),Wood);
        for(int n=0;n<13;n++)
            p.Block(hull,"Deck plank",V((n-6)*.18f,.363f,0),V(.177f,.034f,6.04f),n%2==0?Pine:Oak);

        foreach(int side in new[]{-1,1}) {
            float x=.84f*side;
            // Keep the full waist clear for access from the port or starboard side.
            p.Block(hull,"Float",V(x,.0375f,0),V(.716f,.525f,6.10f),Navy);
            ship.Box("Float contact",V(x,.0375f,0),V(.72f,.525f,6.10f));
            p.Block(hull,"Antifouling",V(x,-.123f,0),V(.720f,.204f,6.10f),Copper);
            p.Block(hull,"Boot stripe",V(x,.006f,0),V(.720f,.054f,6.10f),Cream);
            p.Block(hull,"Rubbing strake",V(x,.305f,0),V(.720f,.08f,6.16f),Navy);
            for (int end=-1; end<=1; end+=2) {
                p.Beam(hull,"Raked end",V(x,-.082f,end*2.938f),V(x,.238f,end*3.31f),
                    .718f,.255f,Navy);
                p.Block(hull,"End cap",V(x,.334f,end*3.196f),V(.716f,.088f,.392f),Ochre);
                // Cap rails stop short of the side access and the centreline tiller.
                float z=end<0?-2.43f:2.08f, len=end<0?1.16f:1.86f;
                Solid("Coaming",V(1.14f*side,.495f,z),V(.096f,.23f,len),Navy);
                p.Block(hull,"Rail cap",V(1.14f*side,.622f,z),V(.12f,.03f,len),Cream);
                p.Block(hull,"Bitt",V(x,.50f,2.78f*end),V(.095f,.24f,.095f),Iron,true);
                p.Block(hull,"Bitt cap",V(x,.626f,2.78f*end),V(.145f,.025f,.145f),Brass,true);
            }
            // Survey marks along the forward rails.
            for(int n=0;n<8;n++)
                p.Block(hull,"Station",V(1.14f*side,.640f,1.20f+n*.25f),
                    V(n%4==0?.114f:.065f,.007f,.018f),Iron);
        }
        Solid("Bow sill",V(0,.456f,2.966f),V(2.17f,.152f,.092f),Navy);
        p.Block(hull,"Name plate",V(0,.57f,2.965f),V(.76f,.165f,.102f),Iron);
        Label(hull,V(0,.57f,2.91f),.51f).text="E I D E R";

        // A short direct-drive engine, a vertical boiler and the exposed tailshaft.
        Transform stove=ship.Mount("vertical"), engine=ship.Mount("cylinder");
        ship.Box("Boiler shell",stove.localPosition+V(0,.50f,0),V(.74f,1,.74f));
        p.Block(stove,"Firebox",V(0,.135f,0),V(.74f,.27f,.74f),Iron);
        p.Block(stove,"Lagging",V(0,.638f,0),V(.72f,.736f,.72f),Navy,true);
        foreach(float h in new[]{.29f,.664f,.984f})
            p.Block(stove,"Hoop",V(0,h,0),V(.74f,.043f,.74f),Brass,true);
        p.Block(stove,"Steam dome",V(0,1.04f,0),V(.535f,.105f,.535f),Iron,true);
        p.Block(stove,"Flue",V(0,1.575f,0),V(.237f,1.0f,.237f),Iron,true);
        p.Block(stove,"Stack band",V(0,1.84f,0),V(.248f,.17f,.248f),Ochre,true);
        p.Block(stove,"Lip",V(0,2.067f,0),V(.276f,.047f,.276f),Navy,true);
        p.Block(stove,"Steam pipe",V(.195f,1.15f,0),V(.064f,.21f,.064f),Copper,true);
        p.Block(stove,"Crossover",V(.195f,1.23f,-.475f),V(.066f,1.015f,.066f),Copper,true)
            .localRotation=Quaternion.Euler(90,0,0);
        p.Block(engine,"Inlet",V(.195f,1,0),V(.066f,.46f,.066f),Copper,true);
        p.Block(engine,"Engine bed",V(0,.067f,0),V(.62f,.134f,.48f),Iron);
        p.Block(engine,"Block",V(.16f,.404f,0),V(.24f,.54f,.34f),Navy);
        p.Block(engine,"Cylinder",V(.16f,.685f,0),V(.305f,.224f,.305f),Brass,true);
        ship.Box("Engine contact",engine.localPosition+V(0,.40f,0),V(.616f,.80f,.47f));
        p.Block(hull,"Shaft log",V(0,.0675f,-1.375f),V(.115f,.115f,1.93f),Iron)
            .localRotation=Quaternion.Euler(-23.38f,0,0);
        p.Block(hull,"Tailshaft",V(0,-.315f,-2.26f),V(.064f,.48f,.064f),Brass,true)
            .localRotation=Quaternion.Euler(90,0,0);
        p.Block(hull,"Stern tube support",V(0,-.057f,-2.18f),V(.095f,.58f,.095f),Navy);
    }
}

}
