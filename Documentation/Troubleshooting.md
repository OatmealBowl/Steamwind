# First steam and troubleshooting

## If the launch is missing

**Keep valued careers closed while diagnosing a problem.** Check the [installation paths](Installation.md), [compatibility](Compatibility.md) and the newest `BepInEx/LogOutput.log` first.

| Symptom | What to check |
| --- | --- |
| No fresh log | Check the Windows x64 BepInEx 5 package, `winhttp.dll` and `doorstop_config.ini` beside `Sailwind.exe`. Use the [loader guide](https://docs.bepinex.dev/articles/user_guide/installation/index.html). |
| No plugin messages | Look for an extra folder such as `BepInEx/BepInEx` or `BepInEx/plugins/BepInEx`. Extract the archives outside the game and copy just the provided top-level BepInEx folder to the game root. |
| Missing Steamwind dependency | Check for `Loading [Steamwind: Steam Engine Framework 0.6.1]` and `Steamwind API 1 ready` before `Loading [Puffin 0.6.2]`. A loading line alone does not prove successful initialization. |
| Duplicate versions or legacy conflict | Close the game. Search all plugin subfolders for `Steamwind.dll`, `Puffin.dll` and `FirstLight.dll`. Keep one matched pair. Move older product folders and the legacy plugin outside the loader. |
| Missing Puffin.bin | Confirm the log says `Loading [Puffin 0.6.2]`. The hull is embedded. Update the active copy of Puffin.dll and check for duplicates. |
| A paid cask asks you to buy it again | Update Puffin and reload the career. An older purchase can be recovered only if the save recorded ownership. See [other mods](Compatibility.md#playing-with-other-mods). |
| Slot conflict or interface failure | Quit without saving. Verify the ZIP checksums, full product folders, game build and required versions. Test the matched pair in a fresh disposable slot. |
| Good log but no ship | Steamwind alone provides machinery. Puffin is a separate plugin. Check both quays at **Siren Song** in Aestrin, especially if a starter occupies the usual berth. Visit **Fort Aestrin** for refits. |
| Puffin drifts away before purchase | If you started at Siren Song with a dhow in New Beginnings 1.11.3, the boats can overlap. Quit without saving and try the [cog start](Compatibility.md#starting-a-career) in an unused slot. |
| Stalled start or missing items | Stop without saving. Preserve the affected files. Check for missing mods and restore the matching backup. Large mod collections can start slowly. Isolate additional mods on fresh test careers only. |

## Using Virtual Fireman

The optional watch requires Steamwind 0.6.1 and Virtual Fireman 0.1.0. Close other menus and press **F9** aboard. Check the log for missing dependencies and older copies. Empty and rack the shovel and close the door before requesting **Prepare for Departure**. If you changed a fitting by hand, read the interrupted task before selecting **Resume**.

## From cold to slow ahead by hand

1. With **90 gold**, use **F** on the green sale board. Save, quit and check that ownership and stores return on reload. Leave both lines fast, the red stop closed and the reverser neutral.
2. Go down the starboard steps. Aim for **150–160 kg** in the boiler. With empty hands hold **F** on the pump beside the glass for 1.1 seconds. Keep aiming, then release. A full stroke transfers 9 L from reserve. Repeat as needed.
3. Fully open the fire door. Stand near the bunker to reach the shovel. Use **F** on the bunker, then on the firebox. Give the empty grate six 2 kg loads. Rack the shovel.
4. Tap **F** repeatedly on the draught below the door until **100%**. Press the red striker. Check for flame, shut the door and allow several minutes for **5–6 bar**.
5. Tap **R** twice on the draught for **65%**. Bring the fire back to 10–12 kg. Check water and stow the shovel. Close the door and engine grating.
6. Check clearance, stow the anchor and release both lines. Face the three levers to port of the wheel. Use **F** on the right red stop to open it. Tap **F** on the middle reverser for ahead and once on the left regulator for 25%. Use **F** on the wheel, then **A/D** to steer.
7. Check the grate and both water readings about every four real minutes, sooner under load. **R** reduces the regulator. Before reversing, close it, select neutral and wait for zero RPM. **Backspace** isolates steam aboard. The launch still coasts. Shut the draught separately.

If the engine will not turn, check the stop after loading, direction, regulator, pressure and water. Below 64 kg, pump immediately. At 32 kg the fire and drive cut out. Replenish reserve, pump above 64 kg and relight. Boiler water is for machinery only.

**Overboard** · Swim clear and approach the starboard ladder beside the wheelhouse, forward of the nameboard. Aim between the uprights and use **Board Puffin**. Read the fee and cargo warning before accepting the game’s Recover Boat option.

## If the engine stops unexpectedly

Check the boiler water, gear and red stop. Puffin cuts thrust when Sailwind loses track of you aboard. If you’re still over the deck, your settings can survive a gap of up to a quarter of a second. After a full stop you must reset the controls yourself. Low boiler water can also put the fire out.

If it happens while walking aboard, note where you stood and the water reading. Before restarting, look for `Steam stop` in `%USERPROFILE%\AppData\LocalLow\Raw Lion Workshop\Sailwind\Player.log`. Copy just the relevant lines and remove any personal information.

## Pushing off from a quay

Stand on solid ground close to Puffin for a couple of seconds. Aim at the outside rail, away from the loading gates and ladder. Hold Use when the **Push** prompt appears. The lines will limit how far she moves. You cannot push the hull while swimming or aboard. To climb back aboard from the water, surface beside the starboard ladder and use **Board Puffin**.

## Preferences and help

Open **F8** when moored. Time continues. Use **Save & close** and save the career separately. Puffin creates `BepInEx/config/net.steampacket.puffin.cfg`. The framework needs no player settings file. To reset Puffin preferences, close the game, back up and move only that file outside the installation, then restart. Restore the copy to undo the reset.

If the issue persists, use [Puffin Issues](https://github.com/OatmealBowl/Puffin/issues) or [Steamwind Issues](https://github.com/OatmealBowl/Steamwind/issues). Include exact versions, installation method, mods, steps, expected and observed results. Attachments are optional. Remove private paths, user names and account details before sharing. Never uninstall to troubleshoot an owned ship. See [withdrawal](Withdrawal.md).
