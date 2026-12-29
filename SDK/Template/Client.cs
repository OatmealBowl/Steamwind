using LaunchSettings;
using System;
using System.Collections;
using System.IO;
using BepInEx;
using Steamwind;
using UnityEngine;

namespace Launches.__ASSEMBLY__ {

[BepInPlugin(Identity, "__TITLE__", "0.1.0")]
[BepInDependency("net.steampacket.steamwind", "0.6.0")]
public sealed class Client : BaseUnityPlugin {
    public const string Identity = "__ID__";
    public SteamLaunch Vessel { get; private set; }

    // One client, one definition and one reserved range for this process.
    IEnumerator Start() {
        if (!EngineRoom.Supported) {
            Logger.LogError(EngineRoom.Diagnostic);
            yield break;
        }
        string folder = Path.GetDirectoryName(Info.Location);
        string json = File.ReadAllText(Path.Combine(folder, "Launch.json"));
        VesselDefinition drawing = FleetRegistry.Parse(json);
        if (drawing.Id != Identity) throw new InvalidDataException("Vessel ID differs from plugin ID");
        var registered = FleetRegistry.Register(drawing, folder);
        while (!StartMenu.menuEnabled || !SaveLoadManager.instance) yield return null;

        // Chart to floating origin. Use a different physical berth AND isolated
        // walk space for every boat you intend to run concurrently.
        Vector3 water = new Vector3(5174.86f, .04f, 42747.54f) + FloatingOriginManager.instance.outCurrentOffset;
        Vector3 walk = new Vector3(Outfit.WalkX, 0, Outfit.WalkZ);
        Vessel = SteamLaunch.Build(registered, water, 135, walk, new Vector3(0,Outfit.CentreY,0),
            Outfit.Waterplane, Outfit.InitialCoal, Outfit.InitialFeed, new Vector3(Outfit.SignX,1,.10f), Quaternion.Euler(0,90,0), Fit);
        Logger.LogInfo($"Registered {registered.Key} at {water}");
        while (!GameState.playing || GameState.justStarted || GameState.currentlyLoading) yield return null;

        // The host restores native ownership and the machinery journal. Obtain
        // Plant through Vessel each time. It can change here on a cold restart.
        Vessel.StartWatch();
#if STEAMWIND_RECORD
        Recorder.Attach(Vessel, Logger);
#endif
        var state = Vessel.Plant.Snapshot;
        Logger.LogInfo($"Ready {registered.Key} owned={Vessel.Hull.Save.extraSetting} restored={Vessel.Restored} " +
            $"coal={state.Bunker:F2} feed={state.Feed:F2} work={state.Work:F2}");
    }

    static void Fit(SteamLaunch ship) {
        var parts = new Parts();
        Hull.Fit(ship, parts);
        Panel.Fit(ship, parts);
    }
}

}
