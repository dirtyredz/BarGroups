using System.Linq;
using BarGroups.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace BarGroups.UI
{
    /// <summary>
    /// The group icons and "+", to the right of the colonist bar (the left belongs to the resource readout and
    /// messages), wrapping downwards. Kept left of the learning helper; under the bar when it does not fit beside it.
    /// </summary>
    public static class GroupStrip
    {
        private const float Top = 21f;
        private const float ScreenMargin = 8f;

        public static void OnGUI(ColonistBar bar, BarGroupsComponent component)
        {
            using var state = new GroupIcon.DrawingState(TextAnchor.UpperLeft);
            var groups = component.Groups;
            float portrait = bar.Size.x > 0 ? bar.Size.x : ColonistBar.BaseSize.x;
            float size = StripPlacement.ButtonSize(portrait, BarGroupsMod.Settings.Percent);
            var widths = new float[groups.Count + 1];
            for (int i = 0; i < groups.Count; i++) widths[i] = GroupIcon.Width(size, groups[i].name);
            widths[groups.Count] = StripPlacement.Width(size, 0);
            var place = Place(bar, size, widths);
            Rect Icon(int i) => new Rect(place.Left(i), place.Top(i), place.size, place.size);

            for (int i = 0; i < groups.Count; i++)
                if (DrawGroup(Icon(i), place.LabelWidth(i), groups[i], component)) return;
            DrawNewButton(Icon(groups.Count), component);
        }

        private static StripPlacement Place(ColonistBar bar, float size, float[] widths)
        {
            var locs = bar.DrawLocs;
            float barLeft = Verse.UI.screenWidth / 2f, barRight = barLeft, barBottom = Top;
            if (locs.Count > 0)
            {
                barLeft = locs.Min(l => l.x);
                barRight = locs.Max(l => l.x) + bar.Size.x + 12f * bar.Scale;
                // Below the portraits' name labels and weapon icons.
                barBottom = locs.Max(l => l.y) + bar.Size.y + 32f * bar.Scale + StripPlacement.Gap;
            }
            var helper = LearningHelperRect();
            float rightLimit = (helper?.x ?? Verse.UI.screenWidth) - ScreenMargin;
            return StripPlacement.Choose(barRight + StripPlacement.Gap, Top, barLeft, barBottom, rightLimit,
                Verse.UI.screenHeight - ScreenMargin, size, widths);
        }

        // The panel is drawn above everything in the top right; its rect is stale unless these conditions hold.
        private static Rect? LearningHelperRect()
        {
            var readout = Find.Tutor.learningReadout;
            if (TutorSystem.TutorialMode || !TutorSystem.AdaptiveTrainingEnabled ||
                (!Find.PlaySettings.showLearningHelper && readout.ActiveConceptsCount == 0)) return null;
            return readout.windowRect.width > 0f ? readout.windowRect : (Rect?)null;
        }

        private static bool DrawGroup(Rect icon, float width, BarGroup group, BarGroupsComponent component)
        {
            var strip = GroupIcon.Strip(icon, width);
            var eye = GroupIcon.Eye(icon);
            GroupIcon.Draw(icon, strip, group.name, group.iconKey, group.colorIndex, group.hidden);
            bool overEye = Mouse.IsOver(eye);
            if (overEye) Widgets.DrawHighlight(eye);
            else if (Mouse.IsOver(icon)) Widgets.DrawHighlight(icon);
            else if (Mouse.IsOver(strip)) Widgets.DrawHighlight(strip);

            if (!Find.WindowStack.IsOpen<FloatMenu>())
            {
                if (!overEye) TooltipHandler.TipRegion(icon, "BarGroups.GroupTip".Translate(group.name));
                var tip = (group.hidden ? "BarGroups.ToggleShowTip" : "BarGroups.ToggleHideTip").Translate(group.name);
                TooltipHandler.TipRegion(eye, tip);
                TooltipHandler.TipRegion(strip, tip);
            }

            bool toggle = Widgets.ButtonInvisible(eye) || Widgets.ButtonInvisible(strip);
            if (!toggle && !Widgets.ButtonInvisible(icon)) return false;
            if (Event.current.button == 1) GroupActions.OpenMenu(group, component);
            else if (toggle) component.ToggleHidden(group);
            else GroupActions.Select(group);
            Event.current.Use();
            return true;
        }

        private static void DrawNewButton(Rect icon, BarGroupsComponent component)
        {
            GroupIcon.Plus(icon);
            if (Mouse.IsOver(icon)) Widgets.DrawHighlight(icon);
            TooltipHandler.TipRegion(icon, "BarGroups.NewTip".Translate());
            if (!Widgets.ButtonInvisible(icon)) return;
            if (GroupRules.CreatesGroup(Event.current.button)) GroupActions.CreateFromSelection(component);
            Event.current.Use();
        }
    }
}
