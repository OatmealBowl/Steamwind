# Steamwind · API 1

**Steamwind 0.6.1 · Public Beta · OatmealBowl**

Steamwind 0.6.1 is a BepInEx 5 library for original steam vessels. Installing it alone registers no boats. A vessel plugin supplies its definition and geometry. The framework provides a boiler simulation, validated registration, native hull construction, propulsion, ownership and an optional single-screw save lifecycle. No Puffin model, purchase, supply pack or client code ships inside Steamwind. Treat API 1 as a beta interface.

Get Steamwind-SDK-0.6.1.zip separately from the [GitHub release](https://github.com/OatmealBowl/Steamwind/releases). Extract it away from the game for the launch template, TV-01 Minnow, Eider, offline tests, measurement tools and authoring guides. The reference assembly is the runtime’s own `BepInEx/plugins/Steamwind/Steamwind.dll`. The SDK contains no second copy. The snippets here can also be used on their own.

## Optional engineering watch

Version 0.6.1 adds the engineering watch to API 1. The plugin and file versions advance while the assembly identity stays 0.6.0.0. Existing API 1 clients can keep binding. The definition schema and existing single-plant and unsigned network save records are unchanged. Declare a 0.6.1 dependency when compiling against the new members.

SteamLaunch publishes a PlantWatch after StartWatch. A custom vessel can use a NetworkWatch or implement WatchStation directly. Read per-boiler capabilities and use TryOrder only during an authorized tick. Preserve emergency isolation, operator input and the vessel’s own journal. Keep navigation and propulsion with the player. Virtual Fireman is optional. See Guides/EngineeringWatch.md and Tools/EngineeringWatch.cs in the separate SDK for the command table and a two-boiler example with an order preset.

For a vessel whose own plugin implements the whole plant, set `VesselDefinition.ExternalMachinery=true` in 0.6.1. Leave `Boiler`, `Boilers`, `Engines`, `SurfaceCondenser` and `FeedDrive` at their empty or false defaults. Normal registration and slot checks still apply. Both built-in commissioning paths reject this definition. The host implements its own simulation, controls, inventory, saves and safety checks and may publish a `WatchStation`. The flag creates no drive and loads no external code.

## Compatibility and scope

| Layer | Contract |
|---|---|
| Package and loader | Target Steamwind 0.6.1, assembly 0.6.0.0, on Windows Sailwind 1.0.7 (Steam build 27660374), Unity 2019.1.10f1 and BepInEx 5.4.23.5. Install the standalone runtime before dependent vessels. |
| Vessel API | `FleetRegistry.Version` and the definition’s `Api` are both **1**. Use a hard plugin dependency and recompile and test on updates. A dependency floor permits newer binaries without proving their behaviour. Version 0.x carries no general binary or save compatibility guarantee. |
| Save format | `Schema` belongs to the vessel author. Keep it independent of the package and API numbers. Record the exact calibration and installed equipment. Test migrations on duplicate careers. |
| Extension points | Use the documented public members of `Steamwind` and `Kettle` for definitions, hulls, launch lifecycle, machinery, loads, audio, supplies, equipment and journals. Client code owns inputs, assets, yard integration, native rigging and removal. |
| Implementation details | Private and internal types, patch targets, reflected game members, object names, cached indices and serialized field layout may change. Avoid binding to them. The SDK’s sample controls and helper classes belong to those clients. |

API 1 began in 0.4 with the registry, native hull and machinery networks. Version 0.5 added the single-screw launch lifecycle and native world-shift handling. Version 0.6 retains API 1 and adds Eider, the separate developer kit and stricter reference checks. No API 1 members are marked deprecated in this kit. The beta practice is to document replacements in the changelog and mark obsolete members in code where practical. Check for compiler warnings, rebuild against the target assembly and run a cold restart test before upgrading. An incompatible definition contract requires a new API number.

Declare Steamwind 0.6.1 separately. Free independent ships and extensions can be closed source. Credit Steamwind in your docs and link to the [release](https://github.com/OatmealBowl/Steamwind/releases). Ask OatmealBowl before paid use of Steamwind. The separate SDK includes the permissions and file map. Code examples here use MIT.

## Build a launch

Compile against your own game's `Sailwind_Data/Managed` (including the Unity engine modules, Crest and Assembly-CSharp), the loader's `BepInEx/core` and the Steamwind DLL from the package. The SDK README gives a clean build command. Ship your original plugin, definition, authorised assets, acknowledgements and applicable notices. Keep Steamwind separate. Declare `[BepInDependency("net.steampacket.steamwind", "0.6.1")]` on a BepInEx plugin with its own stable ID. Check `EngineRoom.Supported` before creating objects. Log `EngineRoom.Diagnostic` and stop if unsupported. Never use a valued career to develop a boat. The loader probes the required host interfaces. A warning for an unfamiliar build means compatibility still needs a real game trial.

[Example.json](Example.json), under MIT like the code examples, describes a hypothetical launch. The following minimal example shows how to register it and supply a deck. Supply original visuals, a safe surveyed berth and a control station before navigating. The example does not make a complete playable vessel. Place Example.json beside the compiled Courier.dll. Slot 240 and the chart position are illustrative. Never run this sketch with another example at the same berth. Choose an original ID, surveyed berth and free range before starting a new project.

```csharp
using BepInEx;
using Steamwind;
using System.Collections;
using System.IO;
using UnityEngine;

[BepInPlugin("example.works.courier","Courier","0.1.0")]
[BepInDependency("net.steampacket.steamwind","0.6.1")]
public sealed class Courier : BaseUnityPlugin {
    SteamLaunch boat;
    IEnumerator Start() {
        if (!EngineRoom.Supported) {
            Logger.LogError(EngineRoom.Diagnostic);
            yield break;
        }
        string folder = Path.GetDirectoryName(Info.Location);
        string text = File.ReadAllText(Path.Combine(folder, "Example.json"));
        var registration = FleetRegistry.Load(text, folder);
        while (!StartMenu.menuEnabled || !SaveLoadManager.instance) yield return null;
        var berth = new Vector3(5175, .05f, 42747) + FloatingOriginManager.instance.outCurrentOffset;
        boat = SteamLaunch.Build(registration, berth, 135, new Vector3(921, 0, 950),
            new Vector3(0, .06f, 0), 11.2f, 12, 16,
            new Vector3(-.8f, 1, .6f), Quaternion.Euler(0,90,0), Fit);
        while (!GameState.playing || GameState.justStarted || GameState.currentlyLoading)
            yield return null;
        boat.StartWatch();
    }
    void Fit(SteamLaunch ship) {
        var size = new Vector3(1.8f,.12f,6);
        var pos = new Vector3(0,.32f,0);
        ship.Box("Deck contact",pos,size);
        var deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.GetComponent<Collider>().enabled = false;
        deck.transform.SetParent(ship.Hull.Model,false);
        deck.transform.localPosition = pos;
        deck.transform.localScale = size;
        // Parent original equipment under ship.Mount("stove"), "helm" and "gear".
    }
}
```

`Build` takes the registration, world berth, yaw in degrees, unique remote walk origin, local centre of mass, effective waterplane in square metres, initial coal in kg, reserve water in litres, sale sign position and rotation, outfitting callback and optional mast count. Come to a full stop before disembarking. Thrust is cut outside native ownership and boarding conditions.

## Definition reference

`FleetRegistry.Parse(json)` reads a typed definition without registering. `Serialize(definition)` emits JSON. `Register(definition, folder)` snapshots and validates it. `Load(json, folder)` combines reading and registration. `Find(id)` returns the registration or null. Check registration errors at plugin startup and surface the message in your log. Do not silently choose a new slot on conflict. JSON fields are case sensitive. Omit unused fields. Unknown fields, duplicate keys, invalid numeric syntax and trailing data are errors. A document may contain up to 262144 characters. Arrays are limited to 1024 elements. The loader accepts no type tags, comments or executable expressions.

| Fields | Contract |
| --- | --- |
| Api, Id, Name, Author, Description | Set Api to 1. Id is permanent, lower-case ASCII letters, numbers, dots, underscores or hyphens. Name is required. |
| Scene, Slots, Schema | Reserve a contiguous block beginning at Scene. All slots must be in 1–254. Slot zero is reserved. Registration rejects overlapping Steamwind reservations. NativeHull checks the live game table at construction. An offline build cannot survey the installed fleet. Schema is your positive journal version. |
| Port, Price | Purchase port label and positive whole gold. Choose world coordinates and region in the vessel plugin. NativeHull defaults to the region of scene 40. |
| Requires | Optional array of previously registered vessel IDs. Use BepInEx dependency attributes for plugin load order. |
| Asset | Package-relative file to validate. Omit for procedural builds. Each client reads and interprets its own assets. |
| Length, Beam, Lightship | Metres overall and dry kg. Include fixed equipment in dry mass. The launch host adds stores. |
| Probes | Array of local X, Y, Z metres and positive Weight. X starboard, Y up, Z forward. For SteamLaunch give at least four, balanced about the displacement centre. Supply actual offsets relative to the design origin. The host applies the vertical correction once. |
| Mounts | Array of Id, X, Y, Z and optional Asset. The host creates one local transform per mount. |
| Equipment | Array of Id, Kind, Mount, integer Price, Mass and optional Asset. Kind is a client-defined key such as rig, steering, control, instrument, furniture or upgrade. The callback resolves fittings, native masts, interactables and options. No asset is executed or installed implicitly. |
| Boiler, SurfaceCondenser, FeedDrive | For a single machine use the complete Kettle.Spec from the example with your own calibration. The two optional booleans install equipment. Open exhaust is selected initially. |
| Boilers, Engines | For a network specify both arrays instead of Boiler. See the independent mains section below. |

Scale and pressure are gameplay approximations. Validate custom calibrations with a cold firing, a relief cycle and full load. The example's fields specify these groups.

* Bunker, Scoop and Box are fuel masses. FeedTank, Stroke, Capacity, Fill, Warning and Critical describe water inventories and level trips.
* BurnRate is kg/s. HeatingValue is kJ/kg. Efficiency is fractional. CokingTime and FireLag are seconds. BedScale sets the burning surface response.
* Metal, Specific and Latent represent heat capacity, liquid specific heat and latent heat. Volume is cubic metres. Gas, Boiling, Slope, Exchange and Leak calibrate evaporation and environmental loss. Open and Close are the safety limits in gauge bar. Vent limits relief in kg/s.
* Minimum, Useful, Normal and Rated set admission pressures. Torque, Admission, Idle and WorkLimit model indicated work and steam flow. Inertia, Drag and Brake describe shaft dynamics. Pitch, Prop and Churn set slip response and resisting torque. Step bounds integration between 0.001 and 0.02 seconds.

## Operating a single plant

Use `registration.Commission(bunker, tank)` for a new independent Kettle.Plant. SteamLaunch calls this for you. Read `Plant.Snapshot`, `Plant.Pressure`, `Plant.Temperature` and `Plant.Warnings` for gauges. `SteamLaunch.Last` holds the last ordinary machinery reading. Use `SteamLaunch.Force` for the currently applied thrust, which may be zero while the last reading remains available. The snapshot is a value copy. Drive physical controls through `Plant.Command(ActionKey, value)`. Check the returned boolean before playing success feedback. Scoop then Deposit fuel, set Damper between 0 and 1, Light, Pump from the tank, Arm, choose Gear +1 or −1 from neutral at rest and open Throttle from 0 to 1. Cut isolates. Call SelectCondenser(true) only with a fitted surface condenser. ReceiveCoal and ReceiveFeed accept complete measured deliveries only. Do not charge the customer when delivery is refused.

For a physical whistle on a single plant, call `Plant.Whistle(seconds)` once per active interval. It accepts (0, 1] seconds and returns the actual mass in kg. It draws live steam upstream of engine isolation and returns zero below minimum pressure, on a trip or for an invalid interval. Use the result to gate local sound and effects. Release on loss of input, control, pause or reload. Persist neither held input nor audio. `Snapshot.Vented` includes `Whistled`. Use `SafetyLoss` for relief alone.

Check `Navigation.CanDrive(boat, record)` before each force step. Permission ends when the hull rolls or pitches through vertical, even if the player is still on board. Cut admission and apply zero thrust on loss of permission. Returning upright requires manual rearming. The supplied launch host handles this automatically.

The host integrates once per eligible fixed step, including a separate isolated sleep path. Never double-step it. The supplied launch projects body speed and thrust onto the horizontal heading, applies force at the body centre and assumes a fully immersed propeller. A screw mount places visuals only. To model emergence or offset shafts use a custom host. Call `Plant.Advance(dt, advance, ambient, wetted)` with seconds, signed speed relative to water (m/s), ambient °C and immersed fraction 0–1. Apply the mean `Reading.Thrust` in newtons once per eligible physics tick. An interval beyond `320 × Spec.Step` isolates admission and leaves `Reading.Remaining`. Use `Plant.Unattended(seconds)` to account for isolated time without applying force. Validate before recording. `Plant.Restore(spec, text)` requires the matching spec. Reapply runtime feed settings and isolate before resuming.

For a custom native build, construct `NativeHull` inactive, fit the notice, displacement, walk and gameplay surfaces, call Activate once and Bind the registration to the native root. Use `Navigation.CanDrive` to gate thrust. Use `NativeHull.Inventory` to include stores. Supply a distinct mirrored walk origin per boat. The high-level SteamLaunch host includes native registration, hull support, contact helpers, journal validation, machinery timing and single-shaft thrust. Its callback owns actual asset rendering, hardware, moorings, anchor and controls. A network, a custom persistence schema or a yard-changing installation requires a custom host.

## Independent mains

For the following C# fragment, import `Steamwind` and supply the contents of Example.json as `string text`. Create one to sixteen BoilerNode values and one to sixteen EngineNode values. Each has a unique Id, a Header string and a complete Spec. Boilers specify starting Coal and Feed, MaxFlow in kg/s, Condenser and FeedDrive. Engines optionally name an Adapter. Connect equal Header values to share supplies. Use distinct headers for independent channels. Each boiler retains a separate firebox, reserve, hotwell, pump and stop valve. Each engine has a separate shaft. Every header requires a boiler and an engine.

```csharp
var a = FleetRegistry.Parse(text).Boiler;
var boilers = new[] {
    new BoilerNode { Id="main", Header="live", Spec=a, MaxFlow=.08,
                     Coal=14, Feed=50, Condenser=true, FeedDrive=true }
};
var engines = new[] {
    new EngineNode { Id="port", Header="live", Spec=a },
    new EngineNode { Id="starboard", Header="live", Spec=a }
};
var net = new MachineryNetwork(boilers, engines);
net.Recover(0,true);
net.Bypass(0,.7);
net.Boundary(0,0);
net.Boundary(1,0);
net.Advance(.02);
var record = net.Save();
var resumed = MachineryNetwork.Restore(boilers,engines,record);
```

Or define the arrays in JSON and call `registration.CommissionNetwork()`. Indices follow declared order. Use Fire for boiler commands and Drive for engine orders. Isolate closes a boiler's contribution to a header. A hot isolated boiler still needs attention. Use Coal and Water to replenish, Recover for exhaust, Bypass for the driven feed pump, and Boundary for local advance speed and fractional screw immersion. Call Advance with more than zero and at most 60 seconds. Read Boiler, Warning, Pressure, Shaft and Gauge. Apply each mean Gauge.Thrust in newtons at its own shaft. The built-in screw uses positive thrust ahead. A custom IPropulsion.Load returns non-negative resisting torque and unsigned thrust for the current angular velocity. Connect the exact configured adapter ID before stepping. Keep callbacks pure. A failure rolls back the simulation step. A paddle wheel can use this load interface with its own immersion and slip model. The host supplies each force point. A compound plant can be calibrated in aggregate, while separate expansion stages and receiver pressure need another model. Neither configuration ships as a ready-made drive.

Supply is apportioned to simultaneous requests in proportion to demand, limited by each boiler's admission pressure and configured flow. The model approximates a mixed main with negligible stored steam in the pipes. Pumps share shaft travel within a header. In this mode boiler PropWork means total energy exported to the shafts. Use Shaft.Delivered for mechanical work against each screw. Validate checks the fuel, water, heat, shaft and combined export balances. The network record includes topology and calibration identity, boiler records, shaft orders, isolation and bypass. Reconnect custom adapters and reapply external speed and immersion after restore. Save each vessel under its own Registration.Key. Persist before unloading and isolate unattended controls.

## Shared services

The following helpers are opt-in. They register no global stock, replacement audio or player controls.

* `SpatialAudio.Source(model, label, location, nearDistance, optionalClip)` creates an emitter on the native mixer. Supply a loop for machinery or omit it for a one-shot source. `SpatialAudio.Mix(source, gain, pitch, dt, ref nextSample, stride)` fades a single emitter and varies its next entry point in sample frames. Use one counter per clip and zero stride when the attack matters.
* `Furnishing.Place(item, target, gaze, face, walk, walkRoot, size)` tests a loose item's bounds against the mirrored surface, checks neighbouring colliders and returns a PlacementResult. Check ownership, the correct boat, wall attachments and the upward face before calling. The native pointer still owns the drop.
* `SupplyCounter.Open(area)`, `Clear(point, radius)`, `Sold(key)` and `Restock(key, rate, due)` handle native hours, obstructions and a persistent sale timestamp. Use a vessel-specific stable key for each retail position. Supply a pure predicate taking the previous and current hour plus a restock rate. The caller owns prices, stock, spawn and sale logic.
* `Journal.Key(id, scene)` formats the identity. `Seal(payload)` and `TryOpen(raw, expectedHeader, out payload)` preserve the framed UTF-8 checksum. Both accept compact mode for a Base64 checksum. The header is part of the caller's payload. Pass an explicit size limit for large records and validate decoded contents independently. `TryRead(key, out raw)` and `Store(key, record)` access native mod data. Store a prevalidated record during SaveModData and guard SaveGame before writing. The helper does not save to disk or replace backups.

## Save boundaries and verification

A registration key takes the form `id/scene`. API 1 keeps it reserved until process exit. SteamLaunch uses the native scene record for ownership and pose and a checksummed mod record for machinery. On a continuing save, SteamLaunch refuses ownership without a journal and a journal without matching ownership. It also rejects invalid records. In either case saving is blocked. Exit and restore the matching career backup before trying again. Changing the specification, slot or schema requires an explicit migration by the vessel author. A disabled or missing plugin cannot prevent an unsafe save. Back up the complete slot and all required plugins before changes. Supply and test your own safe withdrawal procedure. Removing an owned prototype from a valued career is unsupported.

Run disposable tests for a duplicate ID, collisions, missing assets, malformed JSON, two independent purchases, boarding, real propulsion, save, cold restart and switching. Test every upgrade with cargo and every advertised compatibility combination. The example is a registration reference. It has no moorings, collision survey, shipyard integration or distribution clearance.
