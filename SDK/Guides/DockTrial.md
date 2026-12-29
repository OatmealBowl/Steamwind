# Dock trial · native and scripted tests

[Start here](../README.md) · [TV-01](../Minnow/README.md) · [Eider](../Eider/README.md)

Use a fresh temporary Aestrin career with the required gold. Test the blank vessel, Minnow or Eider individually alongside Steamwind. They share the same berth. No sample modifies an existing starter. Check BepInEx for `Steamwind API 1 ready`, `Registered` and `Ready` with the correct ID and scene. A new unowned launch should report false for both ownership and restoration. If registration or restoration fails, quit without saving.

### Locate and board

The sample launch floats off Siren Song. At the initial floating origin its chart position is (5174.86, 0.04, 42747.54) m with heading 135°. The start area often appears in local coordinates near (54.86, 0.04, 251.54) m. Use chart values for comparisons. The white native sale notice is on the port side beside the boiler. Bring 12 gold for the template or Minnow, 1 gold for Eider. Check the notice disappears and your funds fall by exactly the displayed price. Boarding and disembarkation remain game operations.

The samples are unmoored. Check the location before buying and stay close to the vessel. There is no boarding ladder. Water access and pointer reach vary with waves. The supplied deck is at local Y 0.38 m. A suitable trial observation point is (0.38, 1.13, −1.58) in the launch frame. When aboard, face the bow towards the board behind the cylinder. Use the game's primary interact and alternate interact bindings. Native outlines appear only on the notice, eight keys and tiller. There are no keyboard shortcuts for this boat.

### Raise steam

| Control | Primary | Alternate |
|---|---|---|
| Coal | Transfer one scoop from bunker to firebox, returning any excess | Same |
| Air | Open draught 25% | Close draught 25% |
| Light | Ignite a charged firebox with its draught open | Same |
| Feed | Pump up to one stroke from the finite reserve | Same |
| Arm | Enable admission, subject to boiler protection | Same |
| Gear | Select ahead from neutral | Select astern from neutral |
| Steam | Increase regulator 25% | Decrease regulator 25% |
| Cut | Isolate and return to neutral | Same |
| Tiller | One port steering step | One starboard steering step |

1. From cold, use **Coal six times**, **Air four times**, **Feed once** and **Light**. The display should show a lit fire, roughly 6 kg on the grate and either 8 kg in the bunker and 39 L feed (template or Minnow) or 6 kg in the bunker and 33 L feed (Eider). Coal burns continuously. An unsuccessful operation does not fabricate supplies.
2. Watch pressure build to 4 bar, about three simulation minutes at the example settings. Read pressure, shaft RPM, engine state, regulator, air, firebed, coal, boiler water and reserve directly from the panel. The pointer covers 0 to the valve setting plus one bar.
3. Check water ahead. Select **Arm**, **Gear** once, then **Steam** three times for 75%. Confirm positive thrust and increasing speed. Stand near the stern to operate the wooden tiller. Four equal steps give full throw. Reverse the steps to centre. Steering requires water flow.
4. Reduce **Steam** to zero. In either direction, another use of **Gear** selects neutral. Wait for the shaft to stop before selecting the opposite direction. **Cut** isolates the engine immediately. Momentum and boiler pressure remain. Close **Air** four steps, maintain adequate water and allow the fire to die down.
5. Save only on the disposable career. Exit the entire game and restart with the same files. Check ownership, position, remaining supplies, work and disarmed machinery. The host isolates admission on reload. An operating boiler can cool, so compare totals as well as instantaneous readings.

### Scripted instrumentation

Use a separate testing plugin in the isolated player for repeatable driver calls. Wait until the host says `Ready`, after native loading settles. This code reads a running launch and locates each native control without a reference to the vessel assembly. Replace the Linnet ID with `example.works.minnow` or `example.works.eider` to test the shipped examples.

```csharp
var registered = Steamwind.FleetRegistry.Find("example.local.linnet");
var ship = registered?.Root?.GetComponent<Steamwind.SteamLaunch>();
if (ship == null || !ship.Ready) return;
var buttons = ship.Hull.Model.GetComponentsInChildren<GoPointerButton>();
if (ship.CanDrive) {
    var lever = System.Array.Find(buttons, b => b.gameObject.name == "Air");
    if (lever != null) lever.OnActivate();
}
```

Use the names in the control table with exact case. `OnAltActivate()` selects the alternate operation. Calls have the same boarding and ownership guards as the visible buttons. The notice is `ship.Offer`. `ship.Hull.Save.extraSetting` reports ownership, `ship.Aboard` reports the current boat, `ship.Restored` the journal restore and `ship.Force` the most recent commanded force in newtons. Check `ship.Hull.Body.isKinematic` and `ship.Hull.Probes.enabled` before timing a run.

Note how you operated the controls, whether by hand, by raycast or by calling them from a script. Record any changes to supplies, game speed or starting position. To check propulsion, track the boat’s position and fuel use as well as shaft speed. A turning crank alone won’t tell you whether the boat moved.

### Common failures

| Symptom | Check |
|---|---|
| No plugin | BepInEx version, one copy each, Steamwind 0.6.0 and the four packaged files (the DLL, Launch.json, MIT.txt and Acknowledgement.txt) in one directory. |
| No registration | Read the first exception. Check scene collision, exact JSON field names, project ID, host readiness and current game APIs. Do not change the ID on an owned career. |
| No purchase | Confirm funds are in gold. The name on the definition is metadata. Actual position comes from `Client.cs`. |
| Dead keys | Own and board the launch. Check wakefulness, loading, yard state and orientation. The host denies drive while inverted. |
| No pressure | Check bed, open air, light and water. A dry trip blocks ignition. A lighted cold boiler requires time. |
| No admission | Arm, select gear from neutral with the shaft stationary, set the regulator and check steam pressure. |
| Saves blocked | Quit without saving. Restore a complete matching backup and the corresponding plugin pair. Never remove an owned sample to try to bypass a failed restore. |
