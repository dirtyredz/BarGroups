using System.Collections.Generic;

namespace BarGroups.Core
{
    // Game-free: also compiled into the tests. No Verse/RimWorld/Unity references.
    public class Group<TMember> where TMember : class
    {
        public int id;
        public string name;
        public int colorIndex;
        public string iconKey;
        public bool hidden;
        public List<TMember> members = new List<TMember>();
    }

    /// <summary>Membership rules over a list of groups. A member is in at most one group.</summary>
    public static class GroupRules
    {
        public static bool CreatesGroup(int mouseButton) => mouseButton == 0;

        public static void Assign<TGroup, TMember>(List<TGroup> groups, TGroup target, IEnumerable<TMember> members)
            where TGroup : Group<TMember> where TMember : class
        {
            foreach (var member in members)
            {
                foreach (var group in groups)
                    if (group != target) group.members.Remove(member);
                if (!target.members.Contains(member)) target.members.Add(member);
            }
        }

        public static void Remove<TMember>(Group<TMember> group, IEnumerable<TMember> members) where TMember : class
        {
            foreach (var member in members) group.members.Remove(member);
        }

        public static HashSet<TMember> HiddenMembers<TGroup, TMember>(List<TGroup> groups)
            where TGroup : Group<TMember> where TMember : class
        {
            var hidden = new HashSet<TMember>();
            foreach (var group in groups)
                if (group.hidden) hidden.UnionWith(group.members);
            return hidden;
        }
    }
}
