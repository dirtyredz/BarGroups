# Bar Groups
RimWorld 1.7 mod (`dirtyredz.bargroups`, needs Harmony): colonist groups on the top colonist bar. It writes no colonist settings.

## Use
- Select colonists and left-click **+** to create a group with a flag and an automatic colour.
- Click the square to select members on this map. Click the eye in the lower-right corner or the name underneath to hide or show their portraits. A crossed eye marks hidden groups. The colour and artwork stay the same. Labels widen up to 120 px as space allows. Hover to read the full name.
- Right-click the square, eye or name to hide, show, add or remove selected colonists, edit or delete. **Edit group…** previews the name, icon or initial, and colour together. Save applies them. Cancel or Escape discards the draft.
- In **Mod settings → Bar Groups**, adjust both group and **+** buttons from 100% (portrait size) to 200% in steps of 10%. This applies across saves and follows the bar as portraits shrink.

Each colonist belongs to at most one group. Groups and their appearance are stored per save. Existing v1 groups keep their initials and colours. Unrecognised icons also fall back to initials.

## Known limits
- Hidden colonists are also left out of the vanilla next/previous colonist hotkeys, which follow the bar.
- The icons stay left of the learning helper; on a narrow screen with a full bar they move under the bar.

## Build and test
From the rimworld repo: `scripts/mods/build.ps1 -Mod BarGroups` (staged in `.tmp/dist/BarGroups`).
From this mod directory run `dotnet test Tests/BarGroups.Tests.csproj`.

Regenerate the 128 × 128 textures from the SVGs with `node Source/Art/render-icons.cjs` (Node 22 and local headless Chrome, set `CHROME` for a different executable path).
