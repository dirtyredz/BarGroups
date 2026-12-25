using System;

namespace BarGroups.Core
{
    public sealed class StripPlacement
    {
        public const float Overhang = 4f;
        public const float NameHeight = 22f;
        public const float Gap = 12f;
        public const float LabelGap = Gap - 2 * Overhang;
        public const float MaxLabelWidth = 120;
        public const float Padding = 8;
        public readonly float size;
        private readonly (float left, float top, float width)[] icons;

        public static int Snap(float percent) => (int)Math.Floor((Math.Clamp(percent, 100f, 200f) + 5) / 10) * 10;
        public static float ButtonSize(float portrait, int percent) => portrait * Snap(percent) / 100f;
        public static float NameOffset(float size) => size + 2f;
        public static float Width(float size, float textWidth) =>
            Math.Max(size + 2 * Overhang, Math.Min(MaxLabelWidth, (float)Math.Ceiling(textWidth) + Padding));

        private StripPlacement(float size, int count)
        {
            this.size = size;
            icons = new (float, float, float)[count];
        }

        public float Left(int index) => icons[index].left;
        public float LabelWidth(int index) => icons[index].width;
        public float Top(int index) => icons[index].top;

        // Widths include the centred name strip and a final cell for the + button.
        public static StripPlacement Choose(float besideX, float besideY, float barLeft, float barBottom,
            float rightLimit, float bottomLimit, float size, float[] widths)
        {
            var result = new StripPlacement(size, widths.Length);
            float height = NameOffset(size) + NameHeight;
            float widest = 0;
            foreach (float width in widths) widest = Math.Max(widest, width);

            bool Fit(float start, float y, float cap = MaxLabelWidth)
            {
                float x = start;
                for (int i = 0; i < widths.Length; i++)
                {
                    float width = Math.Min(widths[i], cap);
                    if (x + width > rightLimit)
                    {
                        x = start;
                        y += height + Gap;
                    }
                    result.icons[i] = (x + (width - size) / 2, y, width);
                    x += width + LabelGap;
                }
                return y + height <= bottomLimit;
            }

            float lastStart = rightLimit - widest;
            if (besideX - Overhang <= lastStart && Fit(besideX - Overhang, besideY)) return result;
            float below = Math.Clamp(barLeft - Overhang, 0, Math.Max(0, lastStart));
            if (Fit(below, barBottom) || Fit(0, barBottom)) return result;

            // Limit only the widest labels when the full screen needs more columns.
            int rows = Math.Max(1, (int)((bottomLimit - barBottom + Gap) / (height + Gap)));
            int columns = (widths.Length + rows - 1) / rows;
            float cap = (float)Math.Floor((rightLimit + LabelGap) / columns) - LabelGap;
            Fit(0, barBottom, Math.Max(Width(size, 0), cap));
            return result;
        }
    }
}
