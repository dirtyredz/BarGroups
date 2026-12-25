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

        internal static float Width(float size, string name)
        {
            using var state = new DrawingState(TextAnchor.MiddleCenter);
            Text.Font = GameFont.Tiny;
            return StripPlacement.Width(size, Text.CalcSize(name ?? "").x);
        }

        internal static Rect Strip(Rect icon, float width) => new(icon.center.x - width / 2,
            icon.y + StripPlacement.NameOffset(icon.height), width, StripPlacement.NameHeight);

        internal static Rect Eye(Rect icon)
        {
            float edge = Mathf.Clamp(icon.width * 0.38f, 15, 20);
            return new Rect(icon.xMax + StripPlacement.Overhang - edge, icon.yMax + 2 - edge, edge, edge);
        }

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

        internal static void Face(Rect icon, string name, string key, int? colorIndex)
        {
            using var state = new DrawingState(TextAnchor.MiddleCenter);
            Tile(icon, colorIndex);
            if (key != null && Icons.TryGetValue(key, out var texture))
                Widgets.DrawTextureFitted(icon, texture, 0.76f);
            else
            {
                Text.Font = icon.width < 36 ? GameFont.Small : GameFont.Medium;
                Widgets.Label(icon, GroupAppearance.Initial(name));
            }
        }

        internal static void Draw(Rect icon, Rect strip, string name, string key, int colorIndex, bool hidden)
        {
            using var state = new DrawingState(TextAnchor.MiddleCenter);
            Face(icon, name, key, colorIndex);
            var eye = Eye(icon);
            Widgets.DrawBoxSolid(eye, new Color(0.08f, 0.09f, 0.1f, 0.94f));
            GUI.DrawTexture(eye.ContractedBy(1), hidden ? Hidden : Visible);

            Widgets.DrawBoxSolidWithOutline(strip, new Color(0.10f, 0.11f, 0.13f, 0.96f), Color.black);
            Text.Font = GameFont.Tiny;
            Widgets.Label(strip, (name ?? "").Truncate(strip.width - StripPlacement.Padding));
        }
    }
}
