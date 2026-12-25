using System.Collections.Generic;
using BarGroups.Core;
using UnityEngine;
using Verse;

namespace BarGroups.UI
{
    [StaticConstructorOnStartup]
    internal static class GroupIcon
    {
        private static readonly Color[] Palette =
        {
            new Color(0.20f, 0.45f, 0.75f), new Color(0.70f, 0.28f, 0.25f), new Color(0.25f, 0.55f, 0.30f),
            new Color(0.70f, 0.52f, 0.15f), new Color(0.50f, 0.33f, 0.68f), new Color(0.15f, 0.55f, 0.55f),
            new Color(0.70f, 0.35f, 0.55f), new Color(0.45f, 0.45f, 0.45f),
        };
        private static readonly Dictionary<string, Texture2D> Icons = new();
        private static readonly Texture2D Visible = ContentFinder<Texture2D>.Get("BarGroups/UI/Visible");
        private static readonly Texture2D Hidden = ContentFinder<Texture2D>.Get("BarGroups/UI/Hidden");
        private static readonly Color Neutral = new(0.19f, 0.21f, 0.23f);
        internal static readonly Color Gold = new(1f, 0.87f, 0.56f);

        static GroupIcon()
        {
            foreach (string key in GroupAppearance.Keys)
                Icons.Add(key, ContentFinder<Texture2D>.Get("BarGroups/Icons/" + key));
        }

        internal readonly struct DrawingState : System.IDisposable
        {
            private readonly GameFont font;
            private readonly TextAnchor anchor;
            private readonly Color color;
            private readonly bool wrap;

            internal DrawingState(TextAnchor alignment)
            {
                font = Text.Font;
                anchor = Text.Anchor;
                color = GUI.color;
                wrap = Text.WordWrap;
                Text.Anchor = alignment;
                Text.Font = GameFont.Small;
                GUI.color = Color.white;
                Text.WordWrap = false;
            }

            public void Dispose()
            {
                Text.Font = font;
                Text.Anchor = anchor;
                GUI.color = color;
                Text.WordWrap = wrap;
            }
        }

        internal static Rect Strip(Rect icon) => new(icon.x - StripPlacement.Overhang,
            icon.y + StripPlacement.ToggleOffset(icon.height), icon.width + 2 * StripPlacement.Overhang,
            StripPlacement.ToggleHeight);

        internal static void Tile(Rect rect, int? index)
        {
            Widgets.DrawBoxSolidWithOutline(rect, index.HasValue ? Palette[GroupAppearance.Swatch(index.Value)] : Neutral,
                Color.black);
            Widgets.DrawLineHorizontal(rect.x + 1, rect.y + 1, rect.width - 2, new Color(1, 1, 1, 0.26f));
            Widgets.DrawLineHorizontal(rect.x + 1, rect.yMax - 2, rect.width - 2, new Color(0, 0, 0, 0.4f));
        }

        internal static void Plus(Rect icon)
        {
            Tile(icon, null);
            float length = icon.width * 0.46f;
            float weight = Mathf.Max(2f, icon.width * 0.066f);
            Widgets.DrawBoxSolid(new Rect(icon.center.x - length / 2, icon.center.y - weight / 2, length, weight), Color.white);
            Widgets.DrawBoxSolid(new Rect(icon.center.x - weight / 2, icon.center.y - length / 2, weight, length), Color.white);
        }

        internal static void Face(Rect icon, string name, string key, int? colorIndex, int? hiddenCount = null)
        {
            using var state = new DrawingState(TextAnchor.MiddleCenter);
            bool hidden = hiddenCount.HasValue;
            Rect face = icon;
            if (hidden)
            {
                Widgets.DrawBoxSolidWithOutline(icon, new Color(0.07f, 0.08f, 0.1f, 0.93f),
                    Palette[GroupAppearance.Swatch(colorIndex.Value)], 2);
                GUI.color = new Color(0.67f, 0.67f, 0.67f);
                face.x -= icon.width * 0.07f;
                face.y -= icon.height * 0.07f;
            }
            else Tile(icon, colorIndex);

            if (key != null && Icons.TryGetValue(key, out var texture))
                Widgets.DrawTextureFitted(face, texture, hidden ? 0.61f : 0.76f);
            else
            {
                Text.Font = icon.width < 36 ? GameFont.Small : GameFont.Medium;
                Widgets.Label(face, GroupAppearance.Initial(name));
            }
            if (hidden)
            {
                Text.Anchor = TextAnchor.LowerRight;
                Text.Font = icon.width < 46 ? GameFont.Tiny : icon.width < 72 ? GameFont.Small : GameFont.Medium;
                GUI.color = Color.white;
                Widgets.Label(icon.ContractedBy(3f, 0f), hiddenCount.Value.ToString());
            }
        }

        internal static void Name(Rect strip, string name, bool hidden)
        {
            using var state = new DrawingState(TextAnchor.MiddleLeft);
            Widgets.DrawBoxSolidWithOutline(strip, new Color(0.10f, 0.11f, 0.13f, 0.96f), Color.black);
            Text.Font = GameFont.Tiny;
            float eye = Mathf.Min(14, strip.width * 0.32f);
            float available = Mathf.Max(0, strip.width - eye - 7);
            string label = (name ?? "").Truncate(available);
            float left = strip.center.x - (eye + 3 + Text.CalcSize(label).x) / 2;
            GUI.DrawTexture(new Rect(left, strip.center.y - eye / 2, eye, eye), hidden ? Hidden : Visible);
            Widgets.Label(new Rect(left + eye + 3, strip.y, available, strip.height), label);
        }
    }
}
