# Eider · instrumented survey launch

Two floats leave a channel for one centre screw. A second instrument above the control board shows signed thrust, helm angle, forward speed and cumulative work. The flywheel and propeller share the shaft’s signed angular velocity. This is a developer project. It appears in game only if you compile and install it yourself.

From the [extracted SDK](../README.md), with the three paths in `$refs` set, run these commands once in a new directory.

```powershell
$project = Join-Path $PWD 'Work\Eider'
.\New-Vessel.ps1 -Project $project -Eider
$build = .\Build-Vessel.ps1 -Project $project @refs -Bench
$build.Archive
```

## What changes from Minnow

| Part | Where to inspect it |
|---|---|
| Two floats, a continuous walkable bridge and machinery clearances | `Hull.cs` creates the solids and their paired contact surfaces. |
| Sixth mount and gauge | `Launch.json` places `instrument` above `controls`. `RequiredMounts.txt` includes both. Removing the instrument and its equipment row still fails the build. |
| Live dynamometer | `Survey.cs` extends the shared `Panel`. It reads `SteamLaunch.Force`, projects hull velocity along the bow and reads work from the current plant. The speed includes water movement. |
| Buoyancy and engine | Twelve equal probes flank the centreline at ±0.84 m. The 6.80 × 2.40 m hull weighs 1,872 kg dry. `Outfit.cs` uses 8.8 m² of waterplane, 12 kg coal and 36 L reserve. The boiler starts with 42 kg water. Nominal thermal input is 207 kW. |

The offline bench estimates 1,962 kg and 0.223 m immersion. At fixed inflow after six charges and one pump stroke, expect about 170 s to 4 bar and 492 N mean ahead thrust over the next 20 s. Actual speed, trim and handling depend on the host and sea state.

## Dock checks

Use only Steamwind and the generated Eider ZIP over the loader, in a fresh disposable Aestrin career. Look for `example.works.eider/241` and buy at Siren Song for **1 gold**. Follow the [dock trial](../Guides/DockTrial.md). Check the screw sign when reversing, the helm indication in each direction and increasing work under power. Cut the engine, save and restart. Work and stocks should persist. The sample centres its tiller on restart.

Eider shares the examples’ berth. Keep them apart and verify slot 241 is free. Do not reuse a career from an earlier prototype. The project supplies no stock merchant, anchor, mooring lines, yard adapter or withdrawal mechanism. Retire the entire test career with its plugins.
