# Compatibility, updates and rollback

**Recommended for Puffin 0.6.2 and Steamwind 0.6.1** · Windows x64, [Sailwind](https://store.steampowered.com/app/1764530/Sailwind/) 1.0.7 (Steam build 27660374, Unity 2019.1.10f1), [BepInEx 5.4.23.5](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5) with its included HarmonyX 2.9.0. Other game builds, systems and loader versions, including BepInEx 5.4.23.6, remain unverified. An interface check cannot establish full game compatibility.

| What you install | Expected behaviour |
| --- | --- |
| Steamwind 0.6.1 alone | API 1 loads. No player ship appears until a vessel plugin is installed. |
| Puffin 0.6.2 with Steamwind 0.6.1 | Matched beta pair. Either the official bundle or the two individual packages will supply it. |
| Puffin without Steamwind 0.6.1 | Unsatisfied dependency. Install Steamwind 0.6.1 before opening the career. |
| Virtual Fireman 0.1.0 with Steamwind 0.6.1 | Optional. F9 opens the watch. Requires a compatible vessel to give orders. |
| Puffin Complete Bundle | All three plugins. Manual is the initial preset on a clean installation. |
| Multiple versions | Unsupported. Keep one copy of each plugin. Move legacy `FirstLight.dll` and its folder outside the game. |

Steamwind and Puffin have independent versions. Puffin 0.6.2 requires `net.steampacket.steamwind` 0.6.1 or later. A later build satisfying this minimum still needs compatibility checks. The Puffin plugin ID is `net.steampacket.puffin`.

## Playing with other mods

These notes include observations from earlier public beta versions. They describe individual combinations, without guaranteeing your full mod list.

**Economy Overhaul 1.3.5** sets its own prices and returns. Check the shop’s offer. In a Siren Song test, the 60 L cask cost 15 Crowns and the shop offered 8 back for the empty. If an older save records ownership without a price, Puffin can use the cask after reload but cannot reconstruct the original deposit.

**Dizzy’s Fixes 0.3.11** can keep `DropBigCratePastOtherCrates` enabled. Aim at the bunker with purchased coal or at the water inlet with a purchased boiler cask or fresh water barrel. Hold Use for a continuous transfer.

**Mod Synchronizer** needs the Puffin and Steamwind plugins. The hull travels inside Puffin.dll. If a log still reports a missing Puffin.bin, check the active profile for a second or older copy of Puffin.

**SailMaster 0.1.0** showed both sails on a reloaded, owned Puffin. Its group commands raised and lowered them and auto-trim moved a jib sheet. The default menu key is F7.

**[Sailwind Player Model 0.2.6](https://github.com/DiamondMiner99/sailwind-playermodel/releases/tag/v0.2.6)** is optional and installed separately. To sit, stand beside the wheelhouse bench, look down at the middle of the cushion in first person and press your sit key (default **X**). Move to stand. Sitting and standing were tested. Steering while seated remains unverified.

## Starting a career

Start fresh in an unused Aestrin slot. Earn the 90 gold through trade and currency exchange. Keep crowns for provisions. Alternatively, **New Beginnings 1.11.3** can start a cog at Siren Song with custom funds. One tested start used 90 gold and 1,350 Aestrin crowns. With the game shut, that mod’s `[Starting Currency Overrides]` in `BepInEx/config/com.skeptic043.sailwind.newbeginnings.cfg` used `Aestrin = 1350` and `Gold = 90`. These optional settings affect new starts.

For a **New Beginnings 1.11.3** start at Siren Song, avoid the dhow. In one fresh career the two boats started in the same berth, Puffin drifted away and the game reported the dhow sinking. With the cog, Puffin was tied up at the other quay. If the boats overlap on a new start, quit without saving and try a cog in an unused slot.

A test career from Puffin 0.5.2 continued on the beta. This is limited evidence. Earlier careers remain outside the support target. Even a different profile can still use the same save files. Never reopen a withdrawn slot’s old backups without the original dependencies.

## Updating an existing pair

**Keep the current career and update both plugins.** The standard bundle contains Steamwind 0.6.1 and Puffin 0.6.2. The Complete Bundle adds Virtual Fireman 0.1.0. Puffin no longer reads a separate hull file.

1. Quit fully. Follow the [backup instructions](Installation.md). Verify the backup is readable and includes every slot and its companion mod data. Keep the current game version, product versions, archives and complete loader profile recorded together.
2. Read both sets of release notes. Verify each ZIP against the SHA-256 for its exact filename. In PowerShell, `Get-FileHash -Algorithm SHA256 -LiteralPath .\Puffin-Bundle-0.6.2.zip` checks the bundle in the current folder. Stop on any mismatch.
3. Move the old product folders outside the game. Preserve `BepInEx/config` and all unrelated mods. With the game still shut, [install](Installation.md) the refreshed product folders as units. Use the bundle once or install Steamwind first, then Puffin. Never mix manager and manual copies.
4. Check the log for the correct versions and any errors before playing. Verify the selected settings. On a disposable career, check ownership, nameboards, cargo, possessions, machinery, lines and refit before saving and after a complete restart. Keep the backup.
5. If a check fails, stop without saving again. Close Sailwind. Set aside the affected files. Restore the matched pre-update plugin set, settings, entire save folder and corresponding companion data together. Check the game version, then reopen a copy of the original slot. Never load a newly converted slot with older binaries.

An update replaces files while Sailwind is closed. **Removing Puffin from a career requires [controlled withdrawal](Withdrawal.md).**

## Other mods

New Beginnings is optional. Selected map, vessel, yard and gameplay combinations reached purchase in testing. Age of Exploration 0.3.1 had a bookmark error, NAND Fixes 1.5.0 had update and sail errors, and Shipyard Expansion 0.12.2 had a Kakam parts error in runs both with and without this pair. Whole mod collections remain unverified. See [troubleshooting](Troubleshooting.md) if you encounter errors.

## Optional engineering assistance

If you already use Steamwind 0.6.1 and Puffin 0.6.2, you can add Virtual Fireman 0.1.0 on its own. With the game shut, merge its BepInEx folder into the same installation or active profile. Keep just one copy. Existing preferences can survive an update. Check the Automation tab aboard.

To remove the add-on alone, cancel the order, secure the ship, save and quit. Back up, then move the VirtualFireman plugin folder outside the active installation. Keep Puffin and Steamwind installed. No surrender of your vessel is needed. Keep the configuration to restore your preferences when reinstalling.
