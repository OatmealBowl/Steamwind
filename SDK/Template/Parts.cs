using System;
using System.Collections.Generic;
using Steamwind;
using UnityEngine;

namespace Launches.__ASSEMBLY__ {

// Rendered blocks have no solid collider. Add paired walking and world contacts
// via SteamLaunch.Box or explicitly enable a control's trigger on its renderer.
internal sealed class Parts {
    public const string Wood="914B2A", Pine="CB924E", Cream="F2DEA5",
        Brass="CC9042", Iron="202E33", Red="973C27", Green="276255";
    readonly Dictionary<string, Material> palette = new Dictionary<string, Material>();
    public Transform Block(Transform parent, string name, Vector3 at, Vector3 metres,
                           string tint, bool cylinder=false) {
        var part = GameObject.CreatePrimitive(cylinder ? PrimitiveType.Cylinder : PrimitiveType.Cube);
        part.name = name;
        part.GetComponent<Collider>().enabled = false;
        if (!palette.TryGetValue(tint,out var mat)) {
            if (!ColorUtility.TryParseHtmlString("#"+tint,out var c)) throw new ArgumentException(tint);
            palette.Add(tint,mat = new Material(Shader.Find("Standard")) { color=c });
        }
        part.GetComponent<Renderer>().sharedMaterial = mat;
        var t = part.transform;
        t.SetParent(parent,false);
        t.localPosition = at;
        if (cylinder) metres.y *= .5f;
        t.localScale = metres;
        return t;
    }

    public Transform Beam(Transform parent, string name, Vector3 a, Vector3 b,
                          float width, float height, string tint) {
        var rail = Block(parent,name,(a+b)*.5f,new Vector3(width,height,(b-a).magnitude),tint);
        rail.localRotation = Quaternion.LookRotation(b-a,Vector3.up);
        return rail;
    }

    public static TextMesh Label(Transform parent, Vector3 at, float size) {
        var face = NativeHull.Node(parent,"Scale",at).gameObject.AddComponent<TextMesh>();
        face.anchor = TextAnchor.MiddleCenter;
        face.alignment = TextAlignment.Center;
        face.fontSize = 56;
        face.characterSize = size / 56;
        face.color = new Color(1,.90f,.67f);
        return face;
    }
}

}
