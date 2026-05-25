# Abyssal Cycle

A lore-friendly ecological expansion for Subnautica 1.

Adds dynamic creature corpses, scavenger behaviour on existing fauna, and
off-screen predation events to make the ocean feel alive — without ever turning
the player into the instigator of death.

## Status
Early development (Phase 1 — technical setup).

## Project layout

| Dossier | Role |
|---|---|
| `Documentation/` | Handoff, setup guide, design docs |
| `01_Research/` | Decompiled code, visual refs, mod examples |
| `02_Assets_Source/` | Rodin outputs, Blender files, textures, sounds |
| `03_Unity_Project/` | Unity 2019.4 project (AssetBundles) |
| `04_Mod_Source/` | C# mod source (this builds the plugin .dll) |
| `05_Build_Output/` | Compiled .dll output |
| `07_Backups/` | Manual snapshots |

## Build (Windows)

Prerequisites: .NET SDK, Subnautica + BepInEx + Nautilus installed.

```powershell
cd 04_Mod_Source\AbyssalCycle
dotnet build
```

The plugin .dll is copied automatically to
`C:\Games\Subnautica\BepInEx\plugins\AbyssalCycle\` after each build.
If your game lives elsewhere, edit `<SubnauticaDir>` in `AbyssalCycle.csproj`.

Launch Subnautica and check `BepInEx\LogOutput.log` for
`Abyssal Cycle v0.1.0 loading...`.

## Credits
- Built with [Nautilus](https://github.com/SubnauticaModding/Nautilus) and ECC Library.
- 3D assets generated with Rodin AI.
