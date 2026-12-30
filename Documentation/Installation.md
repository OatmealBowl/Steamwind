# Steamwind & Puffin · Install on Windows

**For your first voyage, get [Puffin-Bundle-0.6.1.2.zip](https://github.com/OatmealBowl/Puffin/releases/tag/v0.6.1.2).** This includes both mods. You supply [Sailwind](https://store.steampowered.com/app/1764530/Sailwind/) 1.0.7 and BepInEx 5. No mod manager is needed.

## 1 · Protect your saves

Quit Sailwind and wait for sync. Copy `%USERPROFILE%\AppData\LocalLow\Raw Lion Workshop\Sailwind` and your existing plugins, settings and archives to a dated backup outside the game. Keep every slot and companion file. For a first installation, start in a fresh slot. See [updates](Compatibility.md) for existing installations.

**Updating from an earlier public beta?** Quit Sailwind and back up your saves, plugins and settings. Extract the ZIP outside the game and replace only `BepInEx/plugins/Puffin/Puffin.dll` in your active profile. Keep Steamwind 0.6.0 and your current career. The old `Puffin.bin` can stay where it is. Puffin now ignores it.

## 2 · Fit the loader once

In Steam, right-click Sailwind → **Manage → Browse local files**. The game folder contains `Sailwind.exe`.

If you already have a working manual loader, skip this step. Otherwise get **BepInEx_win_x64_5.4.23.5.zip** from [BepInEx’s release assets](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5). Extract its contents beside `Sailwind.exe`, including `winhttp.dll` and `doorstop_config.ini`. Start to the menu, quit and check for `BepInEx/LogOutput.log`.

## 3 · Install one copy

Extract the bundle elsewhere. Copy its **BepInEx** folder into the game folder, merging folders. Keep the documents for reference. Check these paths relative to `Sailwind.exe`.

```text
BepInEx/plugins/Steamwind/Steamwind.dll
BepInEx/plugins/Puffin/Puffin.dll
```

**Separate downloads** work the same way. Install [Steamwind-0.6.0.zip](https://github.com/OatmealBowl/Steamwind/releases/tag/v0.6.0) first. Add [Puffin-0.6.1.2.zip](https://github.com/OatmealBowl/Puffin/releases/tag/v0.6.1.2) only if you want the launch. Steamwind alone adds no vessel. The SDK is for developers.

## 4 · Check before sailing

At the menu, check the new log for `Steamwind API 1 ready` and, if installed, `Loading [Puffin 0.6.1.2]`. Check for errors afterward. [Resolve problems](Troubleshooting.md) before opening a career.

For your first voyage, start in Aestrin in an unused slot. Buy Puffin at **Siren Song for 90 gold**. Press **F** on the green sign aboard. Save, exit and reopen to verify ownership.

**Before uninstalling, unload and [withdraw Puffin](Withdrawal.md) in every affected career.** Direct removal can prevent loading.
