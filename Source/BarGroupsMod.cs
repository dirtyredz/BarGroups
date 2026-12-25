using BarGroups.Core;
using BarGroups.UI;
using RimWorld;
using UnityEngine;
using Verse;

namespace BarGroups
{
    public sealed class BarGroupsMod : Mod
    {
        internal static BarGroupsSettings Settings { get; private set; }

        public BarGroupsMod(ModContentPack content) : base(content) => Settings = GetSettings<BarGroupsSettings>();

        public override string SettingsCategory() => "BarGroups.Title".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            using var state = new GroupIcon.DrawingState(TextAnchor.MiddleLeft);
            float x = inRect.x, y = inRect.y + 12, width = inRect.width;
            Rect Row(float top) => new Rect(x, y + top, width, 28);
            Settings.Percent = StripPlacement.Snap(Widgets.HorizontalSlider(Row(68), Settings.Percent, 100, 200, true));
            float size = StripPlacement.ButtonSize(ColonistBar.BaseSize.x, Settings.Percent);
            GUI.color = GroupIcon.Gold;
            Widgets.Label(Row(0), "BarGroups.Size".Translate());
            Widgets.Label(Row(145), "BarGroups.Preview".Translate());
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(Row(0), "BarGroups.Measure".Translate(Settings.Percent, size.ToString("0.#")));
            Widgets.Label(Row(96), "BarGroups.Maximum".Translate());
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(Row(96), "BarGroups.Default".Translate());
            Widgets.Label(Row(32), "BarGroups.SizeHelp".Translate());
            Preview.Draw(new Rect(x, y + 180, width, size + 72), size);
            if (Widgets.ButtonText(new Rect(inRect.xMax - 150, y + size + 278, 150, 38), "BarGroups.Reset".Translate()))
                Settings.Percent = 100;
        }

        [StaticConstructorOnStartup]
        private static class Preview
        {
            private static readonly string[] Names = { "Mira", "Kazrov", "Georg" };
            private static readonly Texture2D[] Portraits = System.Array.ConvertAll(Names,
                name => ContentFinder<Texture2D>.Get("BarGroups/Preview/" + name));

            internal static void Draw(Rect area, float size)
            {
                Widgets.DrawBoxSolidWithOutline(area, new Color(0.08f, 0.1f, 0.11f), Color.gray);
                string guard = "BarGroups.Guard".Translate();
                string docs = "BarGroups.Docs".Translate();
                string farm = "BarGroups.Farm".Translate();
                float guardWidth = GroupIcon.Width(size, guard);
                float docsWidth = GroupIcon.Width(size, docs);
                float farmWidth = GroupIcon.Width(size, farm);
                float total = 3 * 60 + StripPlacement.Gap + guardWidth + docsWidth + farmWidth
                    + 3 * StripPlacement.LabelGap + StripPlacement.Overhang + size;
                float x = area.center.x - total / 2;
                float y = area.y + 23;
                Text.Anchor = TextAnchor.MiddleCenter;
                for (int i = 0; i < Portraits.Length; i++, x += 60)
                {
                    GUI.DrawTexture(new Rect(x, y, 48, 48), Portraits[i]);
                    Widgets.Label(new Rect(x - 6, y + 48, 60, 22), Names[i]);
                }
                x += StripPlacement.Gap;
                void Sample(string name, float width, string key, int color, bool hidden = false)
                {
                    var icon = new Rect(x + (width - size) / 2, y, size, size);
                    GroupIcon.Draw(icon, GroupIcon.Strip(icon, width), name, key, color, hidden);
                    x += width + StripPlacement.LabelGap;
                }
                Sample(guard, guardWidth, "Swords", 0);
                Sample(docs, docsWidth, "Medical", 1, true);
                Sample(farm, farmWidth, "Leaf", 2);
                GroupIcon.Plus(new Rect(x + StripPlacement.Overhang, y, size, size));
                Text.Anchor = TextAnchor.UpperLeft;
            }
        }
    }
}
