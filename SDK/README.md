# Steamwind 0.6.1 · Launch builder

**OatmealBowl · Public Beta · API 1 · Windows x64**

Build an original single-screw launch from a minimal template or examine two working examples. TV-01 Minnow fits a timber hull. Eider puts a dynamometer and a direct-drive flywheel on a twin-pontoon survey boat. All three use the same nine controls, finite stores, purchase sign and machinery journal. The examples use original procedural geometry and materials. Neither loads with an ordinary Steamwind installation.

[API reference](API.md) · [Engineering orders](Guides/EngineeringWatch.md) · [Minnow](Minnow/README.md) · [Eider](Eider/README.md) · [Dock trial](Guides/DockTrial.md) · [Workshop](Guides/Workshop.md) · [Authoring and recovery](Guides/Authoring.md)

Steamwind 0.6.1 adds an optional engineering watch to each example. With Virtual Fireman installed, board your launch and press F9. Without it, work the controls by hand. Both use the same plant and finite stores.

## 1 · Gather your own build references

Extract the separate Steamwind-0.6.1.zip and Steamwind-SDK-0.6.1.zip downloads from the [Steamwind release](https://github.com/OatmealBowl/Steamwind/releases) into two empty work folders outside the game. The kit includes no game, loader, framework binary, ship library or Puffin code.

| Prerequisite | Check |
|---|---|
| PowerShell 7 | Use `pwsh`. The reference build used 7.7.0. |
| Full .NET SDK 8.0.100 or later | Check `dotnet --list-sdks`. Tested with 8.0.424. The builder uses the first suitable stable SDK’s Roslyn compiler and targets the game libraries directly. No IDE, package restore or network connection is required to compile. |
| .NET Framework 4.8 on Windows | Runs the optional `-Bench` console executable. |
| Sailwind 1.0.7 | Steam build 27660374, Unity 2019.1.10f1. Keep your entire `Sailwind_Data\Managed` directory intact, including Assembly-CSharp, Crest, UnityEngine modules and framework libraries. |
| BepInEx 5.4.23.5 | Use the profile's `BepInEx\core`, including BepInEx.dll and 0Harmony.dll (HarmonyX). Use the [Windows x64 loader](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5). |
| Steamwind 0.6.1 | Use `BepInEx\plugins\Steamwind\Steamwind.dll` from the runtime ZIP. No second ship is required. |
| Blender | Optional. The [workshop](Guides/Workshop.md) explains how to create a blank metric plan and round-trip mount coordinates. |

Open PowerShell 7 **in the extracted SDK folder**. Replace the three illustrative paths with the actual locations on your machine. These paths are read-only inputs.

```powershell
$refs = @{
  Managed   = 'D:\Sandbox\Sailwind\Sailwind_Data\Managed'
  Core      = 'D:\Sandbox\Loader\BepInEx\core'
  Steamwind = 'D:\Sandbox\Steamwind-0.6.1\BepInEx\plugins\Steamwind\Steamwind.dll'
}
$refs.Values | ForEach-Object { Resolve-Path -LiteralPath $_ }
```

## 2 · Build one or both examples

The following block generates each project once, compiles it and runs the offline checks. Keep the same terminal session so `$refs` remains available. Existing project folders are protected. Use only the build line to repeat a build.

```powershell
.\New-Vessel.ps1 -Project .\Work\Minnow -Minnow
$minnow = .\Build-Vessel.ps1 -Project .\Work\Minnow @refs -Bench
$minnow.Archive

.\New-Vessel.ps1 -Project .\Work\Eider -Eider
$eider = .\Build-Vessel.ps1 -Project .\Work\Eider @refs -Bench
$eider.Archive
```

| Example | Scene | Gold | Cold mass | Time to 4 bar | Mean thrust |
|---|---:|---:|---:|---:|---:|
| TV-01 Minnow | 248 | 12 | 2,254 kg | 181.7 s | 546.4 N |
| Eider | 241 | 1 | 1,962 kg | 170.4 s | 491.7 N |

These are reference bench readings for six charges, full air and one pump stroke, then 20 simulated seconds at 75% regulator against 1.5 m/s inflow. The bench checks registration, mounts, stores, pressure, shaft output, a restored record and two opposed shafts on a separate main. It calculates nominal heat, fuel duration and displacement. It cannot establish native flotation, input, speed, career persistence or safe cargo limits. Use the [dock trial](Guides/DockTrial.md) for in-game checks.

## 3 · Start your own vessel

```powershell
$project = Join-Path $PWD 'Work\Linnet'
.\New-Vessel.ps1 -Project $project -Name Linnet -Id example.local.linnet -Scene 242
$build = .\Build-Vessel.ps1 -Project $project @refs -Bench
$build | Format-List
Get-FileHash -LiteralPath $build.Archive
```

Choose an original lowercase ID, a short assembly name beginning with a capital letter and an unoccupied native scene range. Check `Scene` through `Scene + Slots − 1` **before first launch**. The snippets use 240 (Courier) and 242 (Linnet). Eider uses 241, Puffin reserves 243–247 including its lines, Minnow uses 248 and ShipShape may use 249. The builder warns about selected reservations. Only the live profile can establish availability.

Change `Hull.cs` for contact and visual geometry, `Launch.json` for machinery, price, mounts and probes, `Outfit.cs` for initial stock, waterplane, sign and remote walk position, and `Client.cs` for the berth and handoff. Keep `RequiredMounts.txt` synchronized with every lookup. The [workshop](Guides/Workshop.md) covers binding and observation. The [authoring guide](Guides/Authoring.md) covers shipyards, migration and multi-shaft drives.

## 4 · Install a test build

Every build writes a unique `build\<id>` directory in its project. The manual ZIP contains `BepInEx/plugins/<name>/<name>.dll` and its adjacent `Launch.json`. Keep these together with MIT.txt and Acknowledgement.txt in the plugin folder. The ZIP’s SHA-256 appears alongside. To record a trial, add `-Record` and follow the workshop instructions. This option compiles a local CSV recorder into that test plugin.

**Use one example at a time in a separate test installation with a disposable Aestrin career.** The examples share a berth. A profile may share real saves, so back up the entire save folder before starting. Merge the Steamwind and generated vessel ZIPs’ BepInEx trees over the test loader exactly once. Keep source, the SDK, bench and compiler output outside plugins. The examples supply no withdrawal mechanism. Retire the test career with its plugins.

## Troubleshooting

| Symptom | Action |
|---|---|
| Script or compiler unavailable | Verify the archive’s origin and checksum. Use a trusted local extraction permitted by your script policy. Check PowerShell 7, the full SDK on PATH and .NET Framework for the bench. |
| Missing assembly or type | Supply the whole matching Managed and core folders, and the runtime release DLL. Check the dependency and file version 0.6.1.0. Assembly identity remains 0.6.0.0. |
| Existing project or missing mount | Rebuild the existing directory or generate into a fresh one. Check case, the required list, equipment and the C# lookup together. |
| No archive or bench failure | Read the first compiler or model message. Restore the stock calibration, build once and change one field at a time. Confirm fuel, feed headroom and the pressure target. |
| Registration or save failure | Quit without saving. Reinstall the exact matching plugins and restore the complete backup. Never reassign an owned ID or slot. See the [dock checklist](Guides/DockTrial.md). |

For a Steamwind issue report include the framework, game, loader, PowerShell and SDK versions, the command with private paths removed, the smallest reproducing project and the first relevant error. Review any optional CSV or log excerpt yourself before sharing. There is no automatic submission.

## What can I make?

I’d love to see your first ship, or even a single engine instrument. Free independent vessels, instruments, unofficial translations and compatibility patches are welcome, including closed-source projects. Optional donations are fine if everyone can get the complete project free. Please ask me before using Steamwind in a paid project or distributing a modified framework.

When sharing a mod that depends on Steamwind, declare the dependency, credit Steamwind in your documentation and link to the original release. For example, “Powered by [Steamwind](https://github.com/OatmealBowl/Steamwind/releases) by OatmealBowl.” Leave Steamwind.dll out of your ZIP. You can freely mirror a complete, unchanged official download with all documentation and notices. See [Steamwind permissions](LICENSES/Steamwind.md).

- The designated code, examples, procedural geometry and example configurations use [MIT](LICENSES/MIT.txt). You can copy, change and sell that code under MIT. Keep the notice with copies or substantial portions. The generator and example ZIPs include it and a separate Steamwind credit.
- Only the optional [fish](Assets/Minnow.svg), [duck](Assets/Eider.svg) and [compass](Assets/Template.svg) use the [artwork permissions](LICENSES/SDK-Assets.md). For a free project, include the notice, credit OatmealBowl and describe your changes. Ask first for paid use or a standalone collection. The builder doesn’t copy these automatically.
- The optional [Blender helper](LICENSES/Blender.md) includes its source and the [GNU GPL](LICENSES/GPL.txt). Its terms are separate.

[File map](FILE-LICENCES.json) · [Third-party credits](THIRD-PARTY-NOTICES.md)
