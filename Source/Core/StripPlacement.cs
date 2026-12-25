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
        public float Top(int index) => y + index / columns * (CellHeight + Gap);
        private float CellHeight => ToggleOffset(size) + ToggleHeight;

        /// <summary>
        /// Beside the bar; under it when nothing fits there or the rows would run off the bottom; across the
        /// whole width when under the bar still overflows. The size is never reduced.
        /// </summary>
        public static StripPlacement Choose(float besideX, float besideY, float barLeft, float barBottom,
            float rightLimit, float bottomLimit, float size, int count)
        {
            float lastStart = rightLimit - size - Overhang;
            StripPlacement At(float x, float y) =>
                new StripPlacement(x, y, size, Math.Max(1, 1 + (int)((lastStart - x) / (size + Gap))));
            bool Fits(StripPlacement p) => p.Top(count - 1) + p.CellHeight <= bottomLimit;

            if (besideX <= lastStart)
            {
                var beside = At(besideX, besideY);
                if (Fits(beside)) return beside;
            }
            var below = At(Math.Max(Overhang, Math.Min(barLeft, lastStart)), barBottom);
            return Fits(below) ? below : At(Overhang, barBottom);
        }
    }
}
