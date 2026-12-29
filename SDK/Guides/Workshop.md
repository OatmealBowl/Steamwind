# Workshop · fitting, sizing and measurement

[Getting started](../README.md) · [API](../API.md) · [Authoring boundaries](Authoring.md)

## Connect the parts

1. In `Launch.json` keep `Api=1`. Set your actual dimensions, dry mass, probes, equipment, boiler and mounting positions. Set `Slots` large enough for all native scene entries, including lines if your host adds those. Use a separate range from every other installed vessel. The standard generator uses one slot.
2. Keep `Client.Identity` identical to `Id`. The client calls `FleetRegistry.Register` once, after checking the host and before building in the native menu. The registry snapshots the definition. Editing a parsed object after registration will not retrofit a live vessel.
3. Set your world berth and yaw in `Client.cs` and unique remote walk location and sign offset in `Outfit.cs`. Add `FloatingOriginManager.instance.outCurrentOffset` exactly once to chart coordinates. Markers in `Launch.json` are local to the vessel. Do not apply the chart offset to them.
4. Supply visible geometry in `Hull.Fit`. The `Parts` helper supplies local boxes, circular columns, strakes and labels. It disables solid contact on each primitive. Pair walking and world contacts with `ship.Box`. Orient the deck for a player looking towards local positive Z. Use positive X to starboard and Y upward.
5. `Panel.Fit` binds a circuit of native `GoPointerButton` controls to the actual plant. The panel is at `ship.Mount("controls")`. The rudder and screw pivot at their corresponding mounts. Do not rotate the helm mesh about the hull origin. Take care that a solid collision surface does not obscure a trigger.
6. Wait for settled play and call `StartWatch()` exactly once. Until then, the persisted plant may replace the cold one. Obtain `ship.Plant` anew in each callback. The host integrates the engine and applies its drive in a fixed step. Never step a hosted engine twice.
7. Check stern clearance and movement with the tiller hard over. The sample rudder approximates lateral force proportional to signed speed squared. Its model omits propeller wash, exposure and side-slip. The example screw uses the standard single-shaft load. It does not sample sea level.

### Add an instrument

During `Fit` create an empty pivot under a mount and add a small off-centre pointer under it. In your component's `LateUpdate`, after `ship.Ready`, drive the pivot from the live reading.

```csharp
var p=ship.Plant;
float fraction = UnityEngine.Mathf.Clamp01((float)(p.Pressure / (p.Config.Open + 1)));
needle.localRotation = UnityEngine.Quaternion.Euler(0, 0, 125 - 250*fraction);
```

[Eider](../Eider/README.md) uses the partial methods in `Panel.cs` to bind a sixth mount in `FitInstruments`, turn a flywheel in `TurnShaft` and refresh the dynamometer in `ReadInstruments`. These calls disappear when the corresponding implementation is absent. The supplied panel updates text five times per game second. The screw reads signed `Snapshot.Omega` in radians per second and advances on the fixed step. `Snapshot.Rpm` is signed RPM. Never derive either from boat speed. A coasting vessel can have an isolated shaft.

## Machine and stock sizing

| Quantity | Unit or calculation |
|---|---|
| `Lightship` | Dry kg including installed hardware. The host does not sum `Equipment[].Mass` automatically. |
| Boiler water | `Fill` cold kg, `Capacity` kg upper limit. Set `Critical < Warning < Fill <= Capacity`. |
| Initial load | `Outfit.InitialCoal` kg and `InitialFeed` L. Water is modelled at 1 kg/L. |
| Consumable mass | Bunker + shovel + grate + feed + boiler water + steam + hotwell. The host adds these to lightship. Do not add coal or water twice. |
| Steady combustion rate | `BurnRate` kg/s is a calibration input. Actual rate depends on firebed, draught and transient response. |
| Nominal heat input | `BurnRate × HeatingValue × Efficiency` in kW, before boiler losses. Minnow gives 216 kW and Eider 207 kW. |
| Cold fuel duration estimate | `14 / 0.012 = 1167` s at nominal burn. Fuel in the box came from that bunker. The observer reports actual consumption. |
| Boiler pressure | Gauge bar. `Open` and `Close` are the safety valve hysteresis limits. `Normal` exceeds `Useful`. |
| Engine output | Read `Plant.Advance` only on an unhosted bench or read `ship.Last` in game. `Thrust` is N, `PowerKW` kW and `Snapshot.Work` cumulative kJ. |
| Flotation estimate | Fresh-water displacement in m³ is total kg divided by 1,000. Additional sinkage for a small added load is kg divided by density and effective waterplane in m². |

For Minnow and the template, `2150 + 14 + 42 + 48 = 2254` kg. A 10.5 m² constant waterplane gives 0.215 m of immersion from the idealized bottom, plus 9.52 mm for 100 kg more. This is a first-order check. The native probes, model datum, hull shape, inertia and waves determine actual freeboard. The estimate gives no safe cargo rating, roll period or metacentric height. Observe loaded and empty conditions with real buoyancy and a recorded track.

## Client mount contract

List every mount your code looks up in `RequiredMounts.txt` in the project root, one exact ID per line. The generator lists the five stock lookups and, on Eider, the sixth instrument. For a new `ship.Mount("instrument")`, append `instrument` to the list and define that mount in `Launch.json`. Keep the list independent of the JSON. If someone removes the mount and its equipment together, every build will still reject the omission. Test this in a throwaway copy. Projects from the early preview without a list fall back to a warning and the five original names. The packer checks the list even without `-Bench`. It does not analyse C# or infer undeclared dynamic lookups. The list is development metadata and stays out of the ZIP.

The default bench reads your actual definition, checks the declared client mounts, validates stock and duplicate registration, drives a fixed inflow trial, checks the saved engine, then exercises two independent shafts on one header. It assumes enough coal to light, room for one pump stroke and the sample's approximate pressure range. Adjust `Tools/Bench.cs` for a materially different plant. Integration time is bounded per call. An oversize call isolates the shaft. Check `Reading.Remaining`.

## Blank Blender plan

The optional script builds an empty, metric authoring scene, a hull extent marker, probe spheres and named component origins. It reads no project libraries. From the SDK directory, with `$project` pointing to a generated client, choose unused output paths. The following command works with Blender on PATH. Blender 5.3.1 was used for the round trip.

```powershell
$tool = (Resolve-Path '.\Tools\Markers.py').Path
$definition = Join-Path $project 'Launch.json'
$plan = Join-Path $project 'Loft.blend'
$export = Join-Path $project 'Adjusted.json'
blender --background --factory-startup --python-exit-code 1 --python $tool -- new $definition $plan
```

Open the generated file, model in collection 02 and reposition the named markers. Preserve their custom IDs. Probe weights are editable custom properties. Keep the metric scale. In Blender, +X is starboard, +Y is forward and +Z is up. The exporter swaps the forward and vertical coordinates when writing Unity's local frame.

```powershell
blender --background --factory-startup --disable-autoexec $plan --python-exit-code 1 --python $tool -- export $definition $export
```

Compare the new JSON against your original and merge intended changes. Missing or duplicated markers and a changed project identity are rejected. The script exports point positions and probe weights only. It leaves the geometry and material pipeline to the client. Rebuild, run the bench and test a new career before using adjusted points.

## Observation runs

```powershell
$observed = .\Build-Vessel.ps1 -Project $project @refs -Record -Bench
```

In a test copy, install the observed ZIP in place of the regular one. The component writes one CSV sample per real second in `BepInEx\config\SteamwindObservations`. Each file holds the ship's chart track, engine clock, signed speed, heading, approximate Unity Euler roll, gauge pressure, RPM, force, inventories, ownership and boarding flags, frame counter and generation-zero collections. Logging affects frame timing. It is deliberately opt-in. Rebuild without `-Record` for normal use.

```powershell
.\Tools\Track.ps1 -Path 'D:\Sandbox\Loader\BepInEx\config\SteamwindObservations\your-run.csv'
```

The reader integrates successive horizontal chart positions while continuously owned and aboard. It excludes paused intervals and discontinuities over 25 m/s. That filter suits a small launch only. It reports mean frame rate over accepted intervals and peak sampled absolute roll. Euler roll is unreliable near a steep pitch and sparse samples miss extrema. Use a high-rate dedicated observer for capsize work. `EnginePerReal` measures engine-clock progression, including sleep if the host advanced during sleep. It is not a speed multiplier or a guarantee of matched world physics. Compare normal and accelerated runs from the same independently captured save with the same controls and no extra grants. This SDK never changes the game's time scale.

The optional marker script is separate GPL-3.0-or-later source. See the [helper notice](../LICENSES/Blender.md) before redistributing it.
