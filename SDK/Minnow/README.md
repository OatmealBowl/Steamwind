# TV-01 Minnow · optional development example

An open timber launch with one boiler, one cylinder, a single screw, a tiller and a compact after control board. Principal dimensions are 7.50 × 2.10 m. Lightship is 2,150 kg. At a cold start the bunker holds 14 kg, reserve 42 L and boiler 48 kg. Lightship includes fixed equipment. The physical calibration uses twelve probes and a nominal 10.5 m² waterplane.

Run these commands from the [SDK directory](../README.md) with the three reference paths in `$refs` already set.

```powershell
$project = Join-Path $PWD 'Work\Minnow'
.\New-Vessel.ps1 -Project $project -Minnow
$build = .\Build-Vessel.ps1 -Project $project @refs -Bench
$build.Archive
```

The generator combines this directory's `Hull.cs` with the shared machinery, controls and JSON definition. The plugin ID is `example.works.minnow`, scene 248 and price 12 gold. These are developer example identifiers. Choose original ones for your own vessel. This sample has no dependency on another boat.

Install only the resulting manual ZIP and Steamwind in a disposable game. The SDK never installs Minnow automatically. Follow the [dock trial](../Guides/DockTrial.md). This example omits ropes, anchor, ladder, sail plan, commercial services, permanent withdrawal, shipyard admission and mod compatibility adapters. It is intended for propulsion and persistence experiments. Discard the complete isolated test career once you finish.
