# Steamwind 0.6.1 · API 1

Steamwind can now tell an engineering add-on what equipment your ship carries and pass its requests to the same machinery that responds to your hand controls. It still works without Puffin or Virtual Fireman. This release keeps API 1.

Compatible vessels can let [Virtual Fireman](https://github.com/OatmealBowl/Virtual-Fireman) continue a job while you’re ashore. The ship checks the drive and safety interlocks before allowing any work. You still control the helm, throttle and gear.

- **Players** · Choose **Steamwind-0.6.1.zip** if installing the framework separately. Steamwind alone adds no ship. Both [Puffin bundles](https://github.com/OatmealBowl/Puffin/releases) already include the runtime.
- **Shipbuilders** · Also get **Steamwind-SDK-0.6.1.zip**. Extract it into a separate work folder. See the [builder guide](https://github.com/OatmealBowl/Steamwind/blob/main/SDK/README.md). Try Minnow, Eider and the new engineering watch example. You can expose the equipment and orders your ship supports and keep your own safety checks.

Target setup is Sailwind 1.0.7 on Windows x64 with BepInEx 5.4.23.5 installed separately. Quit and back up all saves, plugins and settings. Extract outside the game and merge the runtime’s BepInEx folder beside Sailwind.exe. Keep one Steamwind.dll. Check the log for **Steamwind API 1 ready** and any later errors. Check your other vessels’ requirements before opening an existing save. Puffin 0.6.2 and Virtual Fireman 0.1.0 require Steamwind 0.6.1.

Keep Steamwind installed while any vessel, add-on or career needs it. Before removing Puffin, [withdraw her](https://github.com/OatmealBowl/Puffin/blob/main/Documentation/Withdrawal.md) in every affected slot with the vessel and framework installed.

[Installation](https://github.com/OatmealBowl/Steamwind/blob/main/Documentation/Installation.md) · [Permissions](https://github.com/OatmealBowl/Steamwind/blob/main/LICENSE.md) · [Credits](https://github.com/OatmealBowl/Steamwind/blob/main/THIRD-PARTY-NOTICES.md) · [Issues](https://github.com/OatmealBowl/Steamwind/issues)

*Unofficial Sailwind mod by OatmealBowl. AI tools, including OpenAI Codex, assisted development.*
