# Engineering watches

**Steamwind 0.6.1 · API 1**

Your ship can offer engineering assistance without depending on Virtual Fireman. The standard host handles this automatically. A custom host publishes the equipment it actually has. With the optional controller absent, the player works the same machinery by hand.

## Upgrade a launch

Declare `[BepInDependency("net.steampacket.steamwind", "0.6.1")]` and compile against the runtime DLL. The file version is 0.6.1.0. The assembly identity stays 0.6.0.0 so older API 1 vessels can still bind. Steamwind 0.6.0 lacks the watch types. Rebuild clients using these types against 0.6.1. Keep Steamwind and any optional controller in separate downloads.

Call `SteamLaunch.StartWatch()` once as in the template. It publishes `SteamLaunch.Watch` after restoring the plant. Keep using the real hand controls. Report held gestures such as pumping via `Watch.Manual(0, Duties.Feed)` each tick. Leave the same registration ID, scene range, calibration and schema on update. Use a disposable copy to test a loaded restart, with and without assistance. No controller state needs to enter the vessel journal.

## Publish a custom station

For a single `Kettle.Plant`, create one `PlantWatch(key, name, plant)` per commissioned or restored plant. For a `MachineryNetwork`, see the [two-boiler adapter](../Tools/EngineeringWatch.cs). A `NetworkWatch` uses each node’s ID, header, isolation and fitted equipment. Different header strings represent independent circuits. Each header needs at least one engine.

1. Keep a stable, unique key for each vessel. Keep boiler IDs, order and header membership stable across loads. Replace the station when replacing the plant. Never let two stations share an actuator.
2. Validate crew, ownership, loading, yard work, emergency latches and equipment before a tick. Close admission on loss of authority and **before** unattended or sleeping operation. Never make recovery depend on an optional plugin.
3. Report manual input. Call `station.Tick(aboard, safetyHold, sleeping)` immediately before each real machinery step. Include an off-board or suspended tick when permission is lost. Avoid replaying old requests after time jumps. Skip paused and invalid physics. Advance genuine sleep time in bounded slices with propulsion isolated.
4. The host supplies propulsion and water boundary conditions, applies eligible hull forces and persists its own plant. Restore with admission cut. Require deliberate recovery from emergency conditions. A restored engineering hold can use `HeldByOperator` and `Acknowledge()` as in the example. Acknowledging a new order releases only that hold. It must leave the engine isolated.
5. Test without an observer, with an observer in Manual, with orders, and after add-on removal. Test interrupted lighting, refit, a real shortage and a cold application restart.

### Optional orders ashore

Ordinary `Tick(false, ...)` suspends work. A host that supports ongoing orders can use `TickAway(sleeping)` instead during a valid engineering step on an owned vessel with the drive isolated. Check `Navigation.CanTendAway` and the host’s own safety conditions first. Report a suspended tick if a safety hold applies. Keep `Aboard` false. Never grant steering, reset or propulsion access this way.

Only a listener with an existing order and user permission should call `TryContinueOrder()`. It checks all boilers for a trip, emergency, open admission or engaged drive. Authority lasts until that listener returns. Custom stations can check `Authorized` in their actuator guards. Do not replay orders from a journal or use this facility for preset assistance.

## Equipment

`Read(index)` returns a `BoilerWatch` snapshot. A standard station supplies one grate per boiler. A custom station may override `Furnace(index, grate)` with coal, capacity, normal charge in kilograms, ignition and player door states. Index from zero. Keep reads side-effect free and allocation free.

| Property | Interpretation |
|---|---|
| `Id`, `Header`, `Furnaces`, `LitFurnaces` | Persistent equipment identity, circuit and fire counts. |
| `State`, `Spec`, `Pressure`, `Temperature` | Plant state and limits, bar gauge and Celsius. Use station seconds for control timing. |
| `Rpm`, `Demand`, `Propelling` | Single signed shaft speed or mean absolute network speed, normalized demand, and a live propulsion selection. Include pending movement orders in the last flag. |
| `Ready`, `PumpRate`, `JoinDelta` | Readiness in bar gauge, current maximum driven feed in kg per station second, permitted difference for joining a main in bar. Zero leaves calibration or interlock decisions with the host. |
| `Equipment` | Advertise only validated commands that exist. Omit unsupported hardware. Update immediately on removal. |
| `Isolated`, `FeedDrive`, `Bypass`, `FeedOpen` | Header stop closed, shaft feed fitted, return fraction, feed path open. A bypass of one returns all flow. |
| `State.CondenserFitted`, `State.Condensing` | Equipment and selected exhaust path. Selection alone does not produce cooling flow or returned water. |
| `Emergency`, `State.Trip`, `Manual` | Hard lock, safety trip and current player reservations. The host always retains veto power. |

`Supported` is a duty mask for the whole station. Firing, feed, draught, pressure, multiple boilers, mechanical feed and condenser selection are independent bits. On a standard station their availability follows the boiler count and installed equipment. A custom station may narrow that set. A previously stored six-bit custom mask leaves condenser selection off.

## Authority and extensions

A controller subscribes to `WatchStation.Watch` on the main thread and unsubscribes on disable. Use a single writer. A faulting handler is disconnected. Calls to `TryOrder(index, command, value, furnace)` outside an eligible tick return false. Recheck equipment and conditions between calls. Require an explicit request before lighting or joining a boiler, and another request after an interrupted ignition or shutdown. Avoid rewriting duty preferences for temporary actions.

| Equipment | EngineeringCommand | Arguments |
|---|---|---|
| Charge, Ignite | Charge, Ignite | Value zero and local grate index. A player-held shovel or open door reserves the fire. |
| Draught | Draught | Fraction from zero to one. Closing air allows residual heat to decay. |
| Feed | Pump | Value zero. Complete one metered hand stroke using the actual reservoir. |
| Mechanical | Bypass | Return fraction from zero to one. Flow still depends on shaft travel. |
| Condenser | Condenser | One selects recovery. Zero selects exhaust. |
| Isolation | Isolate | One closes the header stop. Zero opens it. |
| FeedValve | FeedValve | One opens the feed path. Zero closes it. |

Each command returns acceptance. A failed call grants no permission to invent a new state. The host must validate physical prerequisites on every call. In a custom `ApplyOrder` route commands through the same limited plant operations as the manual fittings. A derived `PlantWatch` can veto an obstructed control, call the base implementation and mirror successful actions on the ship. The original `TryFire`, `TryPump`, `TryDamper` and `TryBypass` hooks remain available for tending an operating boiler. Mirror both paths where necessary. Use `Stroke` for the hand lever.

Standard commands, exhaust selection and network isolation or bypass changes report manual activity. Explicitly call `Manual` for held controls and bypass changes via `SetEngineering`. Mark both relevant boilers for a shared valve. Manual flags clear after each tick. An operator closing air, banking a fire, isolating a boiler or disengaging a condenser may intend to leave it that way.

For a ship-specific shortcut, override `Recipes` with a stable array of named `OrderRecipe` presets. Set `Key`, `Label`, an ordinary `Job`, `Boiler` (−1 for all) and `Requires`. The example offers a port-side departure preset requiring a condenser and mechanical pump. Check `recipe.Available(station)` before offering it. The ordinary job still checks prerequisites, confirmations, progress and interruptions. These extensions cannot supply custom controller code, add propulsion commands or bypass safety checks. A controller may omit recipes it cannot handle.

## Independent machinery

If a plugin owns its complete engineering simulation, it may register with `ExternalMachinery=true` in Steamwind 0.6.1. Leave all built-in machinery fields empty. Commission your own plant in your plugin and publish a station for the actuators you implement. Normal registration still checks asset paths, the vessel ID and scene range. `Commission`, `CommissionNetwork` and `SteamLaunch.Build` cannot supply another plant for this definition. The host remains responsible for conservation, interlocks, save integrity and compatibility tests. This example reserves an identity only.

```csharp
var registration = FleetRegistry.Register(new VesselDefinition {
    Api=1, Id="example.works.harbour", Name="Harbour", Schema=1,
    Scene=242, Slots=1, Port="Fort Aestrin", Price=24,
    Length=7, Beam=2, Lightship=2100, ExternalMachinery=true
});
```

Check the ID and slot against your installation before trying this. Use `registration.Key` for the station and journal.

## Limits

Unregistered custom machinery needs an adapter. The stock mixed main has negligible pipe storage and finite supply flow. It cannot model separate pressure equalization valves. A more specialized host must enforce its own joining limits and isolation interlocks. Preserve custom equipment settings and manual protections in your own save contract. Any ship that cannot support a particular action safely should omit that capability.
