using BarGroups.Core;
using Verse;

namespace BarGroups
{
    public class BarGroup : Group<Pawn>, IExposable, IRenameable
    {
        public string RenamableLabel { get => name; set => name = value; }
        public string BaseLabel => name;
        public string InspectLabel => name;

        public void ExposeData()
        {
            // Saving must not reference pawns that nothing deep-saves any more.
            if (Scribe.mode == LoadSaveMode.Saving)
                members.RemoveAll(p => p == null || p.Discarded || (p.Destroyed && !Find.WorldPawns.Contains(p)));

            Scribe_Values.Look(ref id, "id");
            Scribe_Values.Look(ref name, "name");
            Scribe_Values.Look(ref colorIndex, "colorIndex");
            Scribe_Values.Look(ref hidden, "hidden");
            Scribe_Collections.Look(ref members, "members", LookMode.Reference);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (members == null) members = new System.Collections.Generic.List<Pawn>();
                members.RemoveAll(p => p == null);
            }
        }
    }
}
