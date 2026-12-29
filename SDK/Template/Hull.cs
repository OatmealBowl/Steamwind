using Steamwind;
using UnityEngine;
using static Launches.__ASSEMBLY__.Parts;

namespace Launches.__ASSEMBLY__ {

// A deliberately plain steam punt. Replace only this outfitter to try another
// silhouette. The panel owns steering, screw animation and physical controls.
internal static class Hull {
    public static void Fit(SteamLaunch ship, Parts p) {
        var model = ship.Hull.Model;
        var deck = new Vector3(0,.30f,0);
        var size = new Vector3(1.96f,.16f,7.50f);
        ship.Box("Deck",deck,size);
        p.Block(model,"Deck",deck,size,Pine);
        foreach (int side in new[]{-1,1}) {
            var rail = new Vector3(side*1.0f,.10f,0);
            p.Block(model,"Side",rail,new Vector3(.10f,1.0f,7.5f),Green);
            ship.Box("Gunwale",new Vector3(rail.x,.46f,0),new Vector3(.10f,.28f,6.25f));
            p.Block(model,"End",new Vector3(0,side<0?.25f:.1f,side*3.695f),
                new Vector3(1.91f,side<0?.70f:1.0f,.11f),Wood);
        }
        p.Block(model,"Bottom",new Vector3(0,-.38f,.35f),new Vector3(2,.09f,6.72f),Iron);
        p.Block(model,"Shaft sleeve",new Vector3(0,-.315f,-3.10f),new Vector3(.073f,.365f,.073f),Iron,true)
            .localRotation=Quaternion.Euler(90,0,0);
        var stack = ship.Mount("vertical");
        p.Block(stack,"Boiler",new Vector3(0,.49f,0),new Vector3(.78f,.98f,.78f),Iron,true);
        p.Block(stack,"Funnel",new Vector3(0,1.5f,0),new Vector3(.2f,1.25f,.2f),Green,true);
        p.Block(ship.Mount("cylinder"),"Engine",new Vector3(0,.27f,0),new Vector3(.4f,.54f,.46f),Wood);
        ship.Box("Firebox",stack.localPosition + Vector3.up*.49f,new Vector3(.72f,.98f,.72f));
    }
}

}
