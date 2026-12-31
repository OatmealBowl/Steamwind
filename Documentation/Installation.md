# Install on Windows

Use **Sailwind 1.0.7 on Windows x64** and **BepInEx 5.4.23.5**. GitHub’s source archives omit the runtime plugins. Select the ZIPs in the release assets.

| Choose one route | Contents |
| --- | --- |
| [Puffin-Bundle-0.6.2.zip](https://github.com/OatmealBowl/Puffin/releases) | Recommended for new players. Includes Puffin and Steamwind. |
| [Puffin-Complete-Bundle-0.6.2.zip](https://github.com/OatmealBowl/Puffin/releases) | Adds Virtual Fireman. Starts in Manual on a clean install. |
| [Steamwind-0.6.1.zip](https://github.com/OatmealBowl/Steamwind/releases) | Framework alone. Install this first if adding individual plugins. |
| [Puffin-0.6.2.zip](https://github.com/OatmealBowl/Puffin/releases) | Launch alone. Requires Steamwind 0.6.1. |
| VirtualFireman-0.1.0.zip | Engineering watch alone. Requires Steamwind 0.6.1. Puffin is optional. |

## 1 · Protect your saves

Quit Sailwind and wait for sync. Copy `%USERPROFILE%\AppData\LocalLow\Raw Lion Workshop\Sailwind` and your plugins, settings and archives to a dated backup outside the game. Include every slot and companion file.

**Updating from an earlier beta?** Keep your career. Update Steamwind and Puffin together. Move old plugin folders outside the active installation first. Preserve configuration and unrelated mods. The launch carries the hull inside Puffin.dll. Follow the [update and rollback instructions](Compatibility.md#updating-an-existing-pair).

## 2 · Fit the loader once

In Steam, right-click Sailwind → **Manage → Browse local files**. Find `Sailwind.exe`.

If you already have a working BepInEx 5 installation, keep it. Otherwise get **BepInEx_win_x64_5.4.23.5.zip** from [BepInEx release assets](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5). Extract its contents beside `Sailwind.exe`, including `winhttp.dll` and `doorstop_config.ini`. Start to the menu, quit and check for `BepInEx/LogOutput.log`.

## 3 · Install one copy

Check the ZIP against the SHA-256 shown with its release. Extract it outside the game. Merge the extracted **BepInEx** folder into the game folder. Keep the documentation and notices. When using a managed profile, install there only. Check the resulting paths relative to `Sailwind.exe` or your active profile.

- Framework · `BepInEx/plugins/Steamwind/Steamwind.dll`
- Launch if selected · `BepInEx/plugins/Puffin/Puffin.dll`
- Watch if selected · `BepInEx/plugins/VirtualFireman/VirtualFireman.dll`

Use just one copy of each plugin. A bundle already supplies the framework. The SDK is a separate download for shipbuilders.

## 4 · Check before sailing

Start to the menu. Look for **Steamwind API 1 ready** and check for errors after the loading lines. For the launch, check **Puffin 0.6.2**. For engineering assistance, check **Virtual Fireman 0.1.0**. [Resolve problems](Troubleshooting.md) before opening a career.

Steamwind alone adds no ship. For your first trip on Puffin, start in Aestrin in an unused slot. Check both quays at **Siren Song**. Press **F** on the green sign to buy the launch for **90 gold**. Save, exit and reopen to verify ownership.

Removing Virtual Fireman alone requires no withdrawal. To remove Puffin, unload and [withdraw the launch](Withdrawal.md) in every affected career with both Puffin and Steamwind installed. Removing those files first can prevent loading.
