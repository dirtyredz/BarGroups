using BarGroups.Core;
using RimWorld;
using UnityEngine;
using Verse;

namespace BarGroups.UI
{
    internal sealed class Dialog_EditGroup : Window
    {
        private readonly BarGroup group;
        private readonly BarGroupsComponent component;
        private string name, key;
        private int color;

        public Dialog_EditGroup(BarGroup group, BarGroupsComponent component)
        {
            this.group = group;
            this.component = component;
            name = group.name ?? "";
            key = GroupAppearance.Resolve(group.iconKey);
            color = group.colorIndex;
            doCloseX = forcePause = absorbInputAroundWindow = true;
        }

        public override Vector2 InitialSize => new(510, 518);
        public override float Margin => 26;

        public override void DoWindowContents(Rect inRect)
        {
            using var state = new GroupIcon.DrawingState(TextAnchor.MiddleLeft);
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0, 0, 420, 32), "BarGroups.Edit".Translate());
            Text.Font = GameFont.Small;
            Widgets.DrawLineHorizontal(0, 42, inRect.width, Color.gray);
            GUI.color = GroupIcon.Gold;
            Widgets.Label(new Rect(0, 62, 360, 24), "BarGroups.Name".Translate());
            Widgets.Label(new Rect(0, 146, 420, 24), "BarGroups.Icon".Translate());
            Widgets.Label(new Rect(0, 330, 420, 24), "BarGroups.Colour".Translate());
            GUI.color = Color.white;
            name = Widgets.TextField(new Rect(0, 92, 326, 34), name);
            var preview = new Rect(inRect.width - StripPlacement.MaxLabelWidth / 2 - 24, 60, 48, 48);
            var strip = GroupIcon.Strip(preview, GroupIcon.Width(preview.width, name));
            GroupIcon.Draw(preview, strip, name, key, color, group.hidden);
            TooltipHandler.TipRegion(strip, name);

            for (int i = 0; i < GroupAppearance.Keys.Count; i++)
            {
                string candidate = GroupAppearance.Keys[i];
                var rect = new Rect(i % 8 * 58, 175 + i / 8 * 58, 48, 48);
                GroupIcon.Face(rect, name, candidate, key == candidate ? color : null);
                TooltipHandler.TipRegion(rect, ("BarGroups.Icon." + candidate).Translate());
                if (Pick(rect, key == candidate)) key = candidate;
            }
            var initial = new Rect(0, 291, 190, 32);
            GroupIcon.Tile(initial, null);
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(initial, "BarGroups.Initial".Translate(GroupAppearance.Initial(name)));
            if (Pick(initial, key == null)) key = null;

            for (int i = 0; i < 8; i++)
            {
                var rect = new Rect(i * 58, 357, 48, 32);
                GroupIcon.Tile(rect, i);
                if (Pick(rect, GroupAppearance.Swatch(color) == i)) color = i;
            }
            Widgets.DrawLineHorizontal(0, 409, inRect.width, Color.gray);
            if (Widgets.ButtonText(new Rect(182, 427, 132, 38), "BarGroups.Cancel".Translate())) Close();
            if (Widgets.ButtonText(new Rect(326, 427, 132, 38), "BarGroups.Save".Translate())) Save();
        }

        private static bool Pick(Rect rect, bool selected)
        {
            if (Mouse.IsOver(rect)) Widgets.DrawHighlight(rect);
            if (selected)
            {
                GUI.color = GroupIcon.Gold;
                Widgets.DrawBox(rect.ExpandedBy(3), 2);
                GUI.color = Color.white;
            }
            return Widgets.ButtonInvisible(rect);
        }

        public override void OnAcceptKeyPressed()
        {
            Event.current.Use();
            Save();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Messages.Message("BarGroups.Blank".Translate(), MessageTypeDefOf.RejectInput, false);
                return;
            }
            component.Edit(group, name.Trim(), key, color);
            Close();
        }
    }
}
