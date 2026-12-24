# Bar Groups
RimWorld 1.7 mod (`dirtyredz.bargroups`, needs Harmony): colonist groups on the top colonist bar. It writes no colonist settings.

## Use
- **Create:** select colonists, click **+** to the right of the colonist bar.
- **Select:** click a group icon (members on the current map).
- **Hide / show:** click the `hide` / `show` button under the icon. A hidden group's portraits leave the bar; the icon dims and shows the member count.
- **Right-click** an icon: hide/show, add selected, remove selected, rename, delete.

A colonist is in at most one group. Groups are saved per save game.

## Known limits
- Hidden colonists are also left out of the vanilla next/previous colonist hotkeys, which follow the bar.
- The icons stay left of the learning helper; on a narrow screen with a full bar they move under the bar.

## Build and test
From the rimworld repo: `scripts/mods/build.ps1 -Mod BarGroups` (staged in `.tmp/dist/BarGroups`).
Tests: `dotnet test Tests/BarGroups.Tests.csproj`.
