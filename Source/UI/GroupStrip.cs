using System.Linq;
using BarGroups.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace BarGroups.UI
{
    /// <summary>
    /// The group icons and "+", to the right of the colonist bar (the left belongs to the resource readout and
    /// messages), wrapping downwards. Kept left of the learning helper; under the bar when nothing fits beside it.
    /// </summary>
    public static class GroupStrip
    {
        private const float CellWidth = 34f;
        private const float CellHeight = 52f;
        private const float IconSize = 30f;
        private const float ToggleHeight = 18f;
        private const float Top = 21f;
        private const float Gap = 10f;
        private const float ScreenMargin = 8f;

        private static readonly Color[] Palette =
        {
            new Color(0.20f, 0.45f, 0.75f), new Color(0.70f, 0.28f, 0.25f), new Color(0.25f, 0.55f, 0.30f),
            new Color(0.70f, 0.52f, 0.15f), new Color(0.50f, 0.33f, 0.68f), new Color(0.15f, 0.55f, 0.55f),
            new Color(0.70f, 0.35f, 0.55f), new Color(0.45f, 0.45f, 0.45f),
        };

        public static void OnGUI(ColonistBar bar, BarGroupsComponent component)
        {
            var place = Place(bar);
            Rect Cell(int i) => new Rect(place.x + i % place.columns * CellWidth, place.y + i / place.columns * CellHeight,
                CellWidth, CellHeight);

            var groups = component.Groups;
            // Indexed, and at most one action per event: a click may change the list.
            for (int i = 0; i < groups.Count; i++)
                if (DrawGroup(Cell(i), groups[i], component)) return;
            DrawNewButton(Cell(groups.Count), component);

            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        private static StripPlacement Place(ColonistBar bar)
        {
            var locs = bar.DrawLocs;
            float barLeft = Verse.UI.screenWidth / 2f, barRight = barLeft, barBottom = Top;
            if (locs.Count > 0)
            {
                barLeft = locs.Min(l => l.x);
                barRight = locs.Max(l => l.x) + bar.Size.x + 12f * bar.Scale;
                // Below the portraits' name labels and weapon icons.
                barBottom = locs.Max(l => l.y) + bar.Size.y + 32f * bar.Scale + Gap;
            }
            var helper = LearningHelperRect();
            float rightLimit = (helper?.x ?? Verse.UI.screenWidth) - ScreenMargin;
            return StripPlacement.Choose(barRight + Gap, Top, barLeft, barBottom, rightLimit, CellWidth);
        }

        // The panel is drawn above everything in the top right; its rect is stale unless these conditions hold.
        private static Rect? LearningHelperRect()
        {
            var readout = Find.Tutor.learningReadout;
            if (TutorSystem.TutorialMode || !TutorSystem.AdaptiveTrainingEnabled ||
                (!Find.PlaySettings.showLearningHelper && readout.ActiveConceptsCount == 0)) return null;
            return readout.windowRect.width > 0f ? readout.windowRect : (Rect?)null;
        }

        private static bool DrawGroup(Rect cell, BarGroup group, BarGroupsComponent component)
        {
            var icon = new Rect(cell.x + 2f, cell.y, IconSize, IconSize);
            var toggle = new Rect(cell.x, icon.yMax + 2f, CellWidth, ToggleHeight);
            int count = GroupActions.MemberCount(group);
            var color = Palette[Mathf.Abs(group.colorIndex) % Palette.Length];
            string initial = group.name.NullOrEmpty() ? "?" : group.name.Substring(0, 1).ToUpper();

            // A hidden group: dimmed, outlined in its color, with the member count.
            Widgets.DrawBoxSolid(icon, group.hidden ? new Color(0.08f, 0.08f, 0.08f, 0.8f) : color);
            GUI.color = group.hidden ? color : new Color(0f, 0f, 0f, 0.6f);
            Widgets.DrawBox(icon, group.hidden ? 2 : 1);
            GUI.color = Color.white;
            if (Mouse.IsOver(icon)) Widgets.DrawHighlight(icon);

            Text.Font = GameFont.Small;
            Text.Anchor = group.hidden ? TextAnchor.UpperLeft : TextAnchor.MiddleCenter;
            Widgets.Label(group.hidden ? icon.ContractedBy(3f, 1f) : icon, initial);
            if (group.hidden)
            {
                Text.Font = GameFont.Tiny;
                Text.Anchor = TextAnchor.LowerRight;
                Widgets.Label(icon.ContractedBy(2f, 0f), count.ToString());
            }

            Widgets.DrawBoxSolid(toggle, new Color(0.12f, 0.12f, 0.12f, 0.75f));
            if (Mouse.IsOver(toggle)) Widgets.DrawHighlight(toggle);
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(toggle, (group.hidden ? "BarGroups.Show" : "BarGroups.Hide").Translate());
            Text.Anchor = TextAnchor.UpperLeft;

            // No tooltips over an open right-click menu.
            if (!Find.WindowStack.IsOpen<FloatMenu>())
            {
                TooltipHandler.TipRegion(icon, "BarGroups.GroupTip".Translate(group.name, count));
                TooltipHandler.TipRegion(toggle, (group.hidden ? "BarGroups.ToggleShowTip" : "BarGroups.ToggleHideTip").Translate(group.name));
            }

            if (Widgets.ButtonInvisible(icon))
            {
                if (Event.current.button == 1) GroupActions.OpenMenu(group, component);
                else GroupActions.Select(group);
                Event.current.Use();
                return true;
            }
            if (Widgets.ButtonInvisible(toggle))
            {
                if (Event.current.button == 1) GroupActions.OpenMenu(group, component);
                else component.ToggleHidden(group);
                Event.current.Use();
                return true;
            }
            return false;
        }

        private static void DrawNewButton(Rect cell, BarGroupsComponent component)
        {
            var icon = new Rect(cell.x + 2f, cell.y, IconSize, IconSize);
            Widgets.DrawBoxSolid(icon, new Color(0.12f, 0.12f, 0.12f, 0.75f));
            if (Mouse.IsOver(icon)) Widgets.DrawHighlight(icon);
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(icon, "+");
            TooltipHandler.TipRegion(icon, "BarGroups.NewTip".Translate());
            if (!Widgets.ButtonInvisible(icon)) return;
            if (GroupRules.CreatesGroup(Event.current.button)) GroupActions.CreateFromSelection(component);
            Event.current.Use();
        }
    }
}
