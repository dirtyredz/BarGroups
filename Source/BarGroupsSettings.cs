using BarGroups.Core;
using Verse;

namespace BarGroups
{
    public sealed class BarGroupsSettings : ModSettings
    {
        private int percent = 100;
        public int Percent
        {
            get => percent;
            set => percent = StripPlacement.Snap(value);
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref percent, "buttonPercent", 100);
            Percent = percent;
        }
    }
}
