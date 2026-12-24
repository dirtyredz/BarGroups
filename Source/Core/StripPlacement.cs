using System;

namespace BarGroups.Core
{
    // Game-free: also compiled into the tests.
    public readonly struct StripPlacement
    {
        public readonly float x;
        public readonly float y;
        public readonly int columns;

        private StripPlacement(float x, float y, int columns)
        {
            this.x = x;
            this.y = y;
            this.columns = columns;
        }

        /// <summary>
        /// Beside the bar (from besideX at besideY) if at least one cell fits before rightLimit; otherwise under the
        /// bar, from its left edge. Either way no cell passes rightLimit; further cells wrap downwards.
        /// </summary>
        public static StripPlacement Choose(float besideX, float besideY, float barLeft, float barBottom,
            float rightLimit, float cellWidth)
        {
            bool beside = besideX + cellWidth <= rightLimit;
            float x = beside ? besideX : barLeft;
            int columns = Math.Max(1, (int)((rightLimit - x) / cellWidth));
            return new StripPlacement(x, beside ? besideY : barBottom, columns);
        }
    }
}
