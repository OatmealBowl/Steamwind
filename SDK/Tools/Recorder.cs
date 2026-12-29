using System;
using System.Globalization;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using Steamwind;
using UnityEngine;

// Optional compile-time switch for development builds. This records the ship's
// chart position and simulation state, with no steering, spawning or time edits.
internal sealed class Recorder : MonoBehaviour {
    SteamLaunch launch;
    StreamWriter file;
    float next;
    public static void Attach(SteamLaunch ship,ManualLogSource log) {
        string path=Path.Combine(Paths.ConfigPath,"SteamwindObservations");
        Directory.CreateDirectory(path);
        string name=ship.Registration.Definition.Id+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+".csv";
        var recorder=ship.Hull.Model.gameObject.AddComponent<Recorder>();
        recorder.launch=ship;
        recorder.file=new StreamWriter(Path.Combine(path,name),false){AutoFlush=true};
        recorder.file.WriteLine("real_s,engine_s,chart_x,chart_z,heading_deg,speed_mps,roll_deg,bar,rpm,n,coal_kg,feed_l,boiler_kg,owned,aboard,frames,gc0");
        log.LogInfo("Observation file "+name);
    }

    void LateUpdate() {
        if (file==null || !launch || !launch.Ready || Time.realtimeSinceStartup<next) return;
        next=Time.realtimeSinceStartup+1;
        var h=launch.Hull;
        Vector3 point=h.Body.position-FloatingOriginManager.instance.outCurrentOffset;
        float speed=Vector3.Dot(h.Body.velocity,h.Body.transform.forward);
        var plant=launch.Plant;
        var x=plant.Snapshot;
        try {
            file.WriteLine(string.Format(CultureInfo.InvariantCulture,
                "{0:F3},{1:F3},{2:F3},{3:F3},{4:F2},{5:F3},{6:F2},{7:F4},{8:F1},{9:F1},{10:F3},{11:F3},{12:F3},{13},{14},{15},{16}",
                Time.realtimeSinceStartup,x.Time,point.x,point.z,h.Body.rotation.eulerAngles.y,speed,
                Mathf.DeltaAngle(0,h.Body.rotation.eulerAngles.z),plant.Pressure,x.Rpm,launch.Force,x.Bunker,
                x.Feed,x.Water,h.Save.extraSetting,launch.Aboard,Time.frameCount,GC.CollectionCount(0)));
        } catch(IOException e) {
            Debug.LogWarning("Steamwind observation stopped. "+e.Message);
            OnDestroy();
        }
    }
    void OnDestroy() { if (file!=null) { file.Dispose();file=null; } }
}
