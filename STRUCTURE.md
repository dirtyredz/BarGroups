# STRUCTURE

## Layout
- `Source/BarGroupsStartup.cs` — applies the mod's Harmony patches at startup.
- `About/`, `LoadFolders.xml`, `Languages/English/Keyed/` — mod metadata and every UI string.
- `Source/Core/` — game-free logic (also compiled into `Tests/`): `Groups.cs` (membership and creation rules), `GroupAppearance.cs` (glyph keys, initials and palette indices), `BarFilter.cs` (which bar entries stay), `StripPlacement.cs` (measured label widths, icon placement and wrapping).
- `Source/BarGroup.cs`, `BarGroupsComponent.cs` — the saved groups (GameComponent, per save).
- `Source/ColonistBarPatches.cs` — the two Harmony patches: filter the bar's cached entries before layout; draw the icons after the bar. The portrait drawer is not patched (Color Coded Mood Bar patches it).
- `Source/UI/` — `GroupStrip.cs` (bar layout and input), `GroupActions.cs` (create, select, menu), `Dialog_EditGroup.cs` (draft and save), `GroupIcon.cs` (shared rendering and texture cache).
- `Source/BarGroupsMod.cs`, `BarGroupsSettings.cs` — global button size, live preview and persistence.
- `Source/Art/` — SVG masters for Icons, UI and Preview. `render-icons.cjs` exports the shipped PNGs in `Textures/BarGroups/`.
- `Tests/` — xunit, no game assemblies.
- `.editorconfig` and `Directory.Build.props` — fail builds on unused private members and fields.
