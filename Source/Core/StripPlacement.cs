using System;

namespace BarGroups.Core
{
    public readonly struct StripPlacement
    {
        public const float Overhang = 4f;
        public const float ToggleHeight = 22f;
        public const float Gap = 12f;
        public readonly float x, y, size;
        public readonly int columns;

        public static int Snap(float percent) => (int)Math.Floor((Math.Clamp(percent, 100f, 200f) + 5) / 10) * 10;
        public static float ButtonSize(float portrait, int percent) => portrait * Snap(percent) / 100f;
        public static float ToggleOffset(float size) => size + 2f;

        private StripPlacement(float x, float y, float size, int columns)
        {
            this.x = x;
            this.y = y;
            this.size = size;
            this.columns = columns;
        }

        public float Left(int index) => x + index % columns * (size + Gap);
        public float Top(int index) => y + index / columns * (ToggleOffset(size) + ToggleHeight + Gap);

        public static StripPlacement Choose(float besideX, float besideY, float barLeft, float barBottom,
            float rightLimit, float size)
        {
            float lastStart = rightLimit - size - Overhang;
            bool beside = besideX <= lastStart;
            float x = beside ? besideX : Math.Max(Overhang, Math.Min(barLeft, lastStart));
            int columns = 1 + (int)((lastStart - x) / (size + Gap));
            return new StripPlacement(x, beside ? besideY : barBottom, size, Math.Max(1, columns));
        }
    }
}
