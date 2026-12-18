**If you're unsure how to install Single Slot Gear, send these two links to an AI assistant and ask for step-by-step help with Ravenfield on Windows.**

BepInEx — <https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6>  
Single Slot Gear — <https://github.com/Bl1tz-kid/Ravenfield-Single-Slot-Gear>

# Single Slot Gear

Equip a HYDRA, a DAGGER and a Workshop NLAW at the same time. Each takes one of the three existing gear slots. The standard deployment screen, primary weapon and sidearm slots stay as they are.

**Windows x64 · Ravenfield · BepInEx 5 · Plugin v1.0.0**

[Download SingleSlotGear-1.0.0.zip](https://github.com/Bl1tz-kid/Ravenfield-Single-Slot-Gear/releases/download/v1.0.0/SingleSlotGear-1.0.0.zip) · [BepInEx 5.4.23.6 for Windows x64](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip)

The Workshop entry is an installation guide. Subscribing alone will not install the plugin. Use the release ZIP linked above. GitHub's **Code → Download ZIP** contains the source.

## Install

1. Close Ravenfield. In your Steam Library, right-click **Ravenfield → Manage → Browse local files**. Keep the folder containing ravenfield.exe open.
2. **Already using BepInEx 5 x64?** Skip to step 3. Otherwise, extract the contents of the BepInEx archive into that folder. Check that winhttp.dll, doorstop_config.ini and the BepInEx folder sit beside ravenfield.exe. If another loader already uses these files, back them up and resolve the conflict before continuing. Launch the game once, wait for the menu and quit.
3. Extract **SingleSlotGear-1.0.0.zip**. Copy its BepInEx folder into the same game folder and merge the folders. Keep just one copy of the plugin. The final layout should look like this.

```text
Ravenfield/
  ravenfield.exe
  winhttp.dll
  doorstop_config.ini
  BepInEx/
    core/
    plugins/
      SingleSlotGear/
        SingleSlotGear.dll
```

## Use and verify

Launch Ravenfield normally. No Mutators checkbox, hotkey or configuration file is needed. Open the standard loadout screen, choose a large item in each gear slot and deploy. You can mix large and regular gear. The example NLAW requires its own Workshop mod.

Open **BepInEx/LogOutput.log** and search for **Single Slot Gear is active.** After the catalog loads, look for **Reclassified** followed by a count of large equipment entries.

- **No log** — Check the loader files beside ravenfield.exe and confirm you used BepInEx 5 for Windows x64.
- **No activation line** — Check for a nested BepInEx/BepInEx folder, duplicate DLLs or loader errors. A DLL in the Workshop or Ravenfield_Data/Mods folder will not load.
- **An item still takes two slots** — Test a stock launcher with other loadout plugins disabled. Check the selected game mode's weapon restrictions and any mod that manages its own equipment slots.

## Compatibility and removal

The plugin changes LargeGear entries to Gear in memory when Ravenfield builds its equipment catalog or registers unlocks. This includes eligible base-game and Workshop equipment. It adds no slots or weapons and does not edit game assemblies or Workshop files. AI and other mods that filter by gear category may see different choices.

The Windows x64 build was checked with BepInEx 5.4.23.6. A previous local deployment test used HYDRA, DAGGER and NLAW together. Updates to Ravenfield or other loadout plugins can affect compatibility. Multiplayer and BepInEx 6 have not been verified.

To uninstall, close the game and move SingleSlotGear.dll outside BepInEx/plugins. Restart and reselect any loadout that relied on the single-slot rule. Leave the loader in place if other plugins use it.

## File integrity

SHA-256 of SingleSlotGear.dll

```text
5667a0d0111766031e81d275d4455923afd8e837b2463c7dee25e7c0a26bc6b3
```

[Plugin source](https://github.com/Bl1tz-kid/Ravenfield-Single-Slot-Gear/blob/main/SingleSlotGear.cs) · [Official BepInEx release](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)
