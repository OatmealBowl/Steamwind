# Authoring a steam vessel

[SDK](../README.md) · [API and network example](../API.md) · [Workshop](Workshop.md) · [Dock trial](DockTrial.md)

## From the test stand to a client plugin

The single-screw sample owns the geometry and controls. Steamwind supplies the native hull and a host with a guarded sale, boiler integration and save callbacks. Keep the host for a simple launch. Use lower-level `NativeHull` and an independent save lifecycle when fitting a yard, networks or alternative drives. Do not run the host and your own fixed-step engine on the same shaft.

`EngineRoom.Supported` verifies the expected integration points. A supported signature on an unfamiliar game build does not guarantee behavioural compatibility. Log the game and library versions, check failure messages and close an unsupported installation without saving. Never let malformed data silently spawn a second vessel with a new ID.

### Resources and equipment

The supplied launch starts with finite onboard stores and no merchant adapter. Use `Plant.Command(Scoop)`, `Deposit` and `Return` for internal transfers. `Pump` transfers reserve to boiler subject to available water and space. Failed commands return false. Treat `Plant.ReceiveCoal(kg)` and `Plant.ReceiveFeed(kg)` as delivery boundaries. They accept a complete metered delivery or reject it. Verify a real source, capacity, owner and price before accepting. Debit the donor exactly once on success. Preserve a recoverable transaction if debit can fail. Do not mix physical item mass and onboard stores for the same delivery.

`Equipment` is a catalogue. It cannot by itself mount a sail, offer a part, change mass or register a yard order. Each client must install fittings, stock and interactive surfaces from its validated definition. Include installed masses once, and recompute mass moments when an off-centre option is changed. Test physical stores and the player both aboard and ashore.

### Native yard integration outline

| Phase | Client responsibilities |
|---|---|
| Admission | Limit your integration to the exact registered native hull. Check yard capability and the hull envelope. Do not modify ordinary vessels. Disable power on entry. |
| Quote | Map native part indices to stable option IDs. Preview visibility, clearance, cost and compatible sail geometry without debiting the customer. |
| Protection | Inspect affected deck areas and cached items. Reject a change that strands or destroys objects. Verify clearance across every position of a movable panel. |
| Confirmation | Recheck funds and possessions. Let the native UI apply the quoted charge once. Install the selected geometry and mirrored colliders with known pivots. Preserve a complete pre-order record for cancellation. |
| Release | Recompute lightship, centre of gravity, collision and rig. Persist the selected IDs. Confirm ownership, item counts and the charge before and after a cold restart. |

API 1 has no universal shipyard adapter. The sample intentionally advertises no yard. A build-specific adapter needs independent runtime evidence for admission, cancellation, confirmation, release and reload. A part selector and a payment callback alone are insufficient.

### Persistence

For `SteamLaunch`, keep `Id`, `Scene`, `Schema` and `Boiler` stable. The host stores native pose and ownership plus a separate checksummed record under `registration.Key`. A continuing owned hull must have its matching journal. The first restore cuts admission. An invalid record blocks saves. Quit without overwriting and restore a matching manual backup. The kit has no generic uninstall or automatic backup facility.

For your own host, validate the object graph, inventory, fitted hardware and drive before saving. Build a complete staged record in a `SaveGame` guard. Store the validated bytes in the game's mod-data callback. On failure, show the cause, block the write and retain the last matching save. Re-read after a complete restart. Never write directly into a running career's save file. A custom read pattern for a **separate** engineering envelope follows. Import `Kettle`, `Steamwind` and `System.IO`.

```csharp
// The old and new versions in this example have the same plant calibration.
// Version 2 records a new operating mode. Version 1 always used manual feed.
static Plant ReadRecord(string raw, string key, Spec matching, out bool driven) {
    string oldHeader="WORKS/1 "+key+"\n";
    string newHeader="WORKS/2 "+key+"\n";
    string engine;
    if (Journal.TryOpen(raw,newHeader,out var body)) {
        string options=body.Substring(newHeader.Length);
        if (options.StartsWith("DRIVEN\n",System.StringComparison.Ordinal)) driven=true;
        else if (options.StartsWith("MANUAL\n",System.StringComparison.Ordinal)) driven=false;
        else throw new InvalidDataException("Unknown feed setting");
        engine=options.Substring(7);
    } else if (Journal.TryOpen(raw,oldHeader,out body)) {
        driven=false;
        engine=body.Substring(oldHeader.Length);
    } else throw new InvalidDataException("Unrecognised or damaged vessel record");
    var plant=Plant.Restore(matching,engine);
    plant.SetEngineering(1,1,driven,0);
    plant.Command(ActionKey.Cut);
    plant.Validate();
    return plant;
}
static string WriteRecord(Plant plant, string key, bool driven) {
    plant.Validate();
    return Journal.Seal("WORKS/2 "+key+"\n"+(driven?"DRIVEN\n":"MANUAL\n")+plant.Save());
}
```

Use these functions only for your own header and custom host. A version change with new boiler constants needs a documented state conversion, conservation tests and the original calibration for reading. The checksum detects damaged payloads. Independently verify that all equipment, ownership and fitted masses agree. Keep the old career until conversion and reload succeed.

### Networks and future drives

`Tools/Bench.cs` demonstrates a boiler feeding two separately commanded shafts. Each engine has an independent direction, regulator, flow demand, angular velocity and output. Set different header IDs for isolated circuits, or add multiple boilers to the same main. Use calibrated `MaxFlow` to constrain supply. The [API example](../API.md) shows service pumps, bypass, boundary input, isolation and serialization. A custom host must supply per-shaft advance speed, immersion and world thrust positions each step. `MachineryNetwork.Restore` needs the same topology and calibration. Reconnect any adapters and supply current boundary conditions.

#### Two screws on one main

`Tools/TwinDriver.cs` is an optional host fragment for the two stock shafts and one boiler constructed by `CheckMains` in `Tools/Bench.cs`. The SDK compiles both and exercises the header, opposing directions, hot record, isolated boiler, restart cuts and ownership errors. The Unity force path requires a separate in-game trial. The template launch uses its own single-shaft driver. Do not run the two drivers together.

1. In your own hull plugin, reserve a unique identity with the registry. Use `registration.Key` for the journal and retain the boiler and engine arrays in port, starboard order. Use `Journal.TryRead` once at career load. Pass the raw record or `null` if absent, plus native ownership, to `TwinDriver.Open`. An unowned display hull has no operational network. Commission a new network once on a genuine first purchase only. Handle mismatches by refusing to run or save.
2. Bind two distinct transforms at the physical screw centres with forward axes pointing ahead. Wire controls to the correct indexed `Drive` or `Fire` command. Check each result. Require a stopped shaft before reversing. Cut both shafts on loss of authority and use `Isolate(0,true)` to shut the common steam supply. Neither action quenches the fire.
3. Call `TwinDriver.Step` once per Unity physics tick with `Time.fixedDeltaTime`. Set `frameReady` only in a live, loaded, unpaused, unshifted physics scene with valid probes outside the yard. A paused tick must never be replayed as extra force. Set `canDrive` only for a sound, owned, crewed vessel clear of storage, recovery and sleep. A valid disconnected step still integrates heat. Handle sleep separately. Supply water velocity and wetted fraction from 0 to 1 at each world point using contemporaneous surface samples. Recalculate stock mass and moments after advancement. Never add the same thrust at the centre as well.
4. In the save guard call `TwinDriver.Stage(net,registration.Key)` for the owned vessel. Check the staged string by opening a separate copy. Store that same string via `Journal.Store` in the corresponding mod-data callback. On any exception, latch a fault, cut power, log the failure, block saves and restore a matching backup. Check for stale callbacks when leaving the scene.
5. Before service, measure straight running with equal loads, opposite yaw from each shaft alone, no second application during origin shift, loss of thrust at emergence, residual heat with isolated admission, and hot restart with no commanded power. Confirm finite stocks against charged purchases. This fragment supplies neither the life-cycle hooks nor native ownership, flotation, inventory, sleep or withdrawal logic.

| Goal | Available now | Additional work |
|---|---|---|
| Single screw | Supplied SteamLaunch, signed shaft and stock screw | Survey actual placement, wake, emergence and safe limits |
| Twin screw | Two engine nodes and separate loads | Own both forces, reaction moments, emergency stops and persistence |
| Side or stern wheel | `IPropulsion.Load` and per-engine `Connect` | A wheel immersion model, slip and drag, correct thrust points and validation |
| Twin-cylinder, compound or triple expansion | Calibrated aggregate boiler demand and torque | Separate cylinder, receiver, cut-off and exhaust thermodynamics are outside the current model |
| Auxiliary machinery | Feed drive, condenser circulation and real resource accounting | New consumers need explicit mass and energy ledgers and independent warm-restart tests |

Keep a custom load callback pure. The framework can roll back a rejected integration step. It cannot unwind an external side effect. Measure each shaft's delivered work and ledger error before claiming more than an aggregate approximation.

## Distribution checklist

The PowerShell builder is a **manual ZIP packer** for this procedural template. Include the complete runtime definition and your compiled DLL. If you add assets, change the explicit file list, verify relative asset paths with the definition loader and test a clean extraction. The supplied builder packages no external models. It copies MIT.txt and Acknowledgement.txt. Add licences and credits for any other assets or code to the explicit file list as needed. Never include game binaries, BepInEx, Steamwind itself, private vessel assets, private source, personal data or credentials. Remove the recorder and development code from a distribution build.

Keep the Steamwind dependency in your plugin metadata. Link to the separate [Steamwind release](https://github.com/OatmealBowl/Steamwind/releases/tag/v0.6.0) and include the required acknowledgement. Choose your own stable IDs in place of `example.works` before sharing your vessel. Include the Steamwind credit and release link in your documentation.

If you offer withdrawal, require all onboard and cached possessions to be removed and the vessel to be unoccupied. Check the native records and mod journal in a safe order. Verify a complete save and a cold reload without the plugin in a separate career. Unsupported direct removal can strand the career. The development examples should be retired with their entire disposable test profiles.

Preserve the generated MIT notice for the example code. The runtime is a separate download. For details see [the permission guide](../README.md) and [file map](../FILE-LICENCES.json).
