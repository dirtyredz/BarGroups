# STRUCTURE

## Layout
- `Source/BarGroupsStartup.cs` — applies the mod's Harmony patches at startup.
- `About/`, `LoadFolders.xml`, `Languages/English/Keyed/` — mod metadata and every UI string.
- `Source/Core/` — game-free logic (also compiled into `Tests/`): `Groups.cs` (membership rules), `BarFilter.cs` (which bar entries stay), `StripPlacement.cs` (icon placement and wrapping).
- `Source/BarGroup.cs`, `BarGroupsComponent.cs` — the saved groups (GameComponent, per save).
- `Source/ColonistBarPatches.cs` — the two Harmony patches: filter the bar's cached entries before layout; draw the icons after the bar. The portrait drawer is not patched (Color Coded Mood Bar patches it).
- `Source/UI/` — `GroupStrip.cs` (icons and input), `GroupActions.cs` (create, select, menu, rename).
- `Tests/` — xunit, no game assemblies.
- `.editorconfig` and `Directory.Build.props` — fail builds on unused private members and fields.
