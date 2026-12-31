# Withdrawing Puffin and removing the plugins

**Withdrawal permanently surrenders Puffin, fitted equipment and machinery stores without reimbursement.** Leave the plugins installed for a break. Direct removal while owning Puffin can stop the save loading.

**Removing just Virtual Fireman?** Skip withdrawal. Quit and move only the VirtualFireman add-on folder out of the active installation. Leave Puffin and Steamwind in place.

## Complete this in every affected slot

1. With the game shut, make and check a [full backup](Installation.md). Keep both plugins installed until you have cleared every affected career. If a slot cannot be opened, restore the matching setup before attempting removal.
2. Bring Puffin alongside and secure her. Press **Backspace** aboard to isolate the engine. Close the draught separately. Move all possessions and cargo ashore or onto another ship. Check the hold, shelves, storage, hooks, decks, furniture, tools, booklet, food and freight. Empty the stove and let inserted fuel burn out. Rack the original shovel. Use or return special coal and boiler-water containers.
3. Stand on solid ground ashore, outside the shipyard, with empty hands. Wait for any save to finish. Press **Left Ctrl + Left Shift + F10**. Read the warning. To confirm, repeat the same chord within **nine seconds**. Stay still with hands empty through both saves.
4. Wait for **Withdrawal saved**. Puffin can still be visible before exit. Use **Esc → Quit Game → Quit** promptly. The dialog mentions saving. After confirmed withdrawal on this version the cleared save stayed unchanged on exit. Do not continue playing or start a separate save. Leave both plugins installed while repeating this process for each other affected slot.

If the warning appears over a settings panel, check the actual withdrawal message. A warning alone does not confirm removal. Let the nine seconds expire to cancel before confirming.

**Refusal or missing confirmation** · Keep the plugins. If items remain attached, clear the ship and repeat both presses when saving is available. On a save conflict, backup failure, missing confirmation or **Withdrawal not confirmed**, quit without saving. Check the original backup and follow [recovery steps](Compatibility.md).

## After all affected slots are clear

- Close Sailwind. Move `BepInEx/plugins/Puffin` outside the game. Check for extra copies. Keep `BepInEx/plugins/Steamwind` while another plugin or career depends on it. Otherwise you can move it out too. Keep the loader and unrelated plugins in place.
- Start the game and inspect each cleared slot. Confirm possessions, freight, balance and other vessels are present before saving. An unloaded operating booklet may display the game’s ordinary navigation text. Stop and recover the backup if anything is missing.
- For a later [reinstallation](Installation.md), the launch must be bought again. Older, pre-withdrawal saves still require the earlier installation.

**Optional extra backup** · In Puffin settings, `[Safety]` → `CopyOnWithdrawal` defaults to off. When enabled, it copies this slot and up to five native backups under `Puffin backups` in the save directory and records `aboard.save` after the first successful save. Keep a full manual backup including companion files.
