using HarmonyLib;
using Verse;

namespace BarGroups
{
    [StaticConstructorOnStartup]
    public static class BarGroupsStartup
    {
        static BarGroupsStartup() => new Harmony("dirtyredz.bargroups").PatchAll(typeof(BarGroupsStartup).Assembly);
    }
}
