using System.Collections.Generic;
using System.Linq;
using BarGroups.Core;
using Verse;

namespace BarGroups
{
    /// <summary>The groups of one save game. Every change re-caches the colonist bar. Never writes to a pawn.</summary>
    public class BarGroupsComponent : GameComponent
    {
        private List<BarGroup> groups = new List<BarGroup>();
        private int nextId = 1;

        public BarGroupsComponent(Game game) { }

        public static BarGroupsComponent Instance => Current.Game?.GetComponent<BarGroupsComponent>();

        public IReadOnlyList<BarGroup> Groups => groups;

        public HashSet<Pawn> HiddenPawns() => GroupRules.HiddenMembers<BarGroup, Pawn>(groups);

        public void Create(List<Pawn> pawns)
        {
            var group = new BarGroup
            {
                id = nextId,
                name = "BarGroups.DefaultName".Translate(nextId),
                iconKey = GroupAppearance.DefaultIcon,
                colorIndex = nextId - 1,
            };
            nextId++;
            groups.Add(group);
            Add(group, pawns);
        }

        public void Edit(BarGroup group, string name, string iconKey, int colorIndex)
        {
            group.name = name;
            group.iconKey = iconKey;
            group.colorIndex = colorIndex;
            Changed();
        }

        public void Add(BarGroup group, List<Pawn> pawns)
        {
            GroupRules.Assign(groups, group, pawns);
            Changed();
        }

        public void Remove(BarGroup group, List<Pawn> pawns)
        {
            GroupRules.Remove(group, pawns);
            Changed();
        }

        public void ToggleHidden(BarGroup group)
        {
            group.hidden = !group.hidden;
            Changed();
        }

        public void Delete(BarGroup group)
        {
            groups.Remove(group);
            Changed();
        }

        public override void FinalizeInit() => Changed();

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref groups, "groups", LookMode.Deep);
            Scribe_Values.Look(ref nextId, "nextId", 1);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && groups == null) groups = new List<BarGroup>();
        }

        private static void Changed() => Find.ColonistBar?.MarkColonistsDirty();
    }
}
