using System;
using System.Collections.Generic;

namespace BarGroups.Core
{
    // Game-free: also compiled into the tests.
    public static class BarFilter
    {
        /// <summary>
        /// Drops hidden entries from the colonist bar's entry list, whose bar groups (one per map or caravan) are
        /// contiguous. A map left empty keeps a placeholder (as vanilla does for a map with no colonists); an
        /// emptied caravan is dropped. Bar group numbers are made consecutive again.
        /// Returns false, leaving everything untouched, when nothing is hidden.
        /// </summary>
        public static bool Apply<TEntry>(List<TEntry> entries, ref int groupCount, Func<TEntry, bool> isHidden,
            Func<TEntry, int> groupOf, Func<TEntry, bool> isMap, Func<TEntry, int, TEntry> withGroup,
            Func<TEntry, int, TEntry> placeholder)
        {
            if (!entries.Exists(e => isHidden(e))) return false;

            var result = new List<TEntry>(entries.Count);
            int next = 0;
            for (int start = 0, end; start < entries.Count; start = end)
            {
                int before = result.Count;
                for (end = start; end < entries.Count && groupOf(entries[end]) == groupOf(entries[start]); end++)
                    if (!isHidden(entries[end])) result.Add(withGroup(entries[end], next));
                if (result.Count == before && isMap(entries[start])) result.Add(placeholder(entries[start], next));
                if (result.Count > before) next++;
            }

            entries.Clear();
            entries.AddRange(result);
            groupCount = next;
            return true;
        }
    }
}
