using System;
using System.Collections.Generic;
using BarGroups.Core;
using BarGroups.UI;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace BarGroups
{
    // The bar has just rebuilt its entry list and is about to lay it out. Filtering here keeps layout, clicks,
    // drag selection and reordering consistent, and leaves the portrait drawer (other mods patch it) alone.
    [HarmonyPatch(typeof(ColonistBarDrawLocsFinder), nameof(ColonistBarDrawLocsFinder.CalculateDrawLocs),
        new[] { typeof(List<Vector2>), typeof(float), typeof(int) },
        new[] { ArgumentType.Normal, ArgumentType.Out, ArgumentType.Normal })]
    public static class HideGroupsPatch
    {
        public static void Prefix(ref int groupsCount)
        {
            var component = BarGroupsComponent.Instance;
            if (component == null) return;
            var hidden = component.HiddenPawns();
            if (hidden.Count == 0) return;

            var bar = Find.ColonistBar;
            Func<ColonistBar.Entry, int, ColonistBar.Entry> withGroup = (e, g) => new ColonistBar.Entry(e.pawn, e.map, g);
            bool changed = BarFilter.Apply(bar.cachedEntries, ref groupsCount,
                e => e.pawn != null && hidden.Contains(e.pawn),
                e => e.group,
                e => e.map != null,
                withGroup,
                (e, g) => new ColonistBar.Entry(null, e.map, g));
            if (!changed) return;

            bar.cachedReorderableGroups.Clear();
            for (int i = 0; i < bar.cachedEntries.Count; i++) bar.cachedReorderableGroups.Add(-1);
        }
    }

    [HarmonyPatch(typeof(ColonistBar), nameof(ColonistBar.ColonistBarOnGUI))]
    public static class GroupStripPatch
    {
        public static void Postfix(ColonistBar __instance)
        {
            if (Event.current.type == EventType.Layout || !__instance.Visible || !Find.PlaySettings.showColonistBar) return;
            var component = BarGroupsComponent.Instance;
            if (component != null) GroupStrip.OnGUI(__instance, component);
        }
    }
}
