<img align="right" src="Media/Gauge.png" width="132" alt="Illustration of a brass steam pressure gauge">

# Steamwind: Steam Engine Framework

**Sailwind · Free public beta 0.6.1 · API 1**

I built Steamwind to run the engine aboard Puffin. If you’ve got a steamship in mind, you can use the same machinery. You choose the hull, fittings and controls. Steamwind handles the fire, boiler, engine and thrust at the screw.

**Just want to sail Puffin?** [Get the Puffin bundle](https://github.com/OatmealBowl/Puffin/releases). It already includes Steamwind. Skip the two separate downloads below.

## Choose a download

| File | Who needs it |
| --- | --- |
| [Steamwind-0.6.1.zip](https://github.com/OatmealBowl/Steamwind/releases) | Players whose vessel needs Steamwind and developers building against it. The runtime alone adds no ship. |
| [Steamwind-SDK-0.6.1.zip](https://github.com/OatmealBowl/Steamwind/releases) | Shipbuilders. Get the runtime above too. The SDK contains a template, examples, tools and guides. |

[Release notes](RELEASE.md) · [Downloads and checksums](https://github.com/OatmealBowl/Steamwind/releases) · [Installation](Documentation/Installation.md) · [Updating](Documentation/Compatibility.md)

Check the **Assets** under the 0.6.1 release. GitHub’s source archives omit the runtime.

## Install Steamwind

1. Use **Sailwind 1.0.7 on Windows x64** with [BepInEx 5.4.23.5](Documentation/Installation.md) installed separately. Quit and back up your save folder, plugins and settings.
2. Extract the runtime ZIP outside the game. Merge its `BepInEx` folder into the folder containing `Sailwind.exe`. Keep just one copy of `BepInEx/plugins/Steamwind/Steamwind.dll`.
3. At the menu, check `BepInEx/LogOutput.log` for `Steamwind API 1 ready` and any later errors. Follow your vessel’s update instructions for an existing career. Use a fresh slot for your first installation.

> **Keep Steamwind installed while a vessel or career needs it.** For Puffin, unload her and [complete withdrawal](Documentation/Withdrawal.md) in every affected slot with both mods installed. Removing files first can break loading. Withdrawal gives no refund.

## Build a steamship

<img align="right" src="Media/Passage.png" width="122" alt="Illustration of a steam launch making way">

1. Extract the SDK and runtime into **separate** work folders outside the game. You’ll need PowerShell 7, a full .NET SDK 8.0.100 or later and your own game and loader files. The optional bench checks need .NET Framework 4.8.
2. Follow the [builder guide](SDK/README.md) to set the three reference paths and build **Minnow**, a little timber launch. Try the bench checks, then take her out in a spare career.
3. Try **Eider**, a twin-pontoon survey boat, for an instrument mount, dynamometer and animated flywheel. Test one example at a time. Open the [API guide](Documentation/API.md) when you’re ready to connect your own machinery.

API 1 covers registration, hull construction, controls, propulsion and effects. Single-screw designs can use its save support. Check the runtime and API versions separately and retest your ship when either changes during the beta. As the vessel author you’ll handle identity, ownership and safe removal.

## Optional engineering assistance

The [engineering watch guide](SDK/Guides/EngineeringWatch.md) shows how to report fitted equipment, provide validated commands and offer extra orders on a compatible vessel. Steamwind works with the watch switched off or absent. Ship authors can use the SDK without installing [Virtual Fireman](https://github.com/OatmealBowl/Virtual-Fireman).

## Share what you build

Free vessels, custom instruments and independent patches are welcome, including closed-source projects. List Steamwind as a separate dependency and leave its DLL out of your download. Credit it and link to the original release in your documentation. A short line like this works.

> Powered by [Steamwind](https://github.com/OatmealBowl/Steamwind/releases), a steam propulsion framework for Sailwind by OatmealBowl.

The runtime is permanently free and its source stays private. Optional donations are fine if everyone can get the full project for free. Ask me first for paid projects or to distribute a modified framework. The [SDK file map](SDK/FILE-LICENCES.json) identifies the MIT-licensed examples, separate artwork and optional GPL Blender helper. Keep their respective notices. [Permissions](LICENSE.md) · [Acknowledgements and third-party notices](THIRD-PARTY-NOTICES.md)

If something goes wrong, try [troubleshooting](Documentation/Troubleshooting.md) or [open an issue](https://github.com/OatmealBowl/Steamwind/issues/new/choose). Remove personal details from logs first. Support is voluntary and there’s no automatic telemetry. I’d love to see what you launch.

[Changes](CHANGELOG.md) · [Ideas for later](ROADMAP.md) · [Contributing](CONTRIBUTING.md) · [Discussions](https://github.com/OatmealBowl/Steamwind/discussions)

*An unofficial Sailwind mod by OatmealBowl. No endorsement by Raw Lion Workshop.*
