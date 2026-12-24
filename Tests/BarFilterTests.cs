using System.Collections.Generic;
using BarGroups.Core;
using Xunit;

public class BarFilterTests
{
    // pawn == null is the placeholder; map == false is a caravan.
    private record E(string pawn, bool map, int group);

    private static (bool changed, int groups) Run(List<E> entries, int groupCount, params string[] hidden)
    {
        var set = new HashSet<string>(hidden);
        bool changed = BarFilter.Apply(entries, ref groupCount, e => e.pawn != null && set.Contains(e.pawn),
            e => e.group, e => e.map, (e, g) => e with { group = g }, (e, g) => new E(null, e.map, g));
        return (changed, groupCount);
    }

    [Fact]
    public void NothingHiddenLeavesEverythingAlone()
    {
        var entries = new List<E> { new E("a", true, 0), new E("b", false, 1) };
        Assert.Equal((false, 5), Run(entries, 5, "nobody"));
        Assert.Equal(2, entries.Count);
    }

    [Fact]
    public void RemovesOnlyHiddenEntriesKeepingOrder()
    {
        var entries = new List<E> { new E("a", true, 0), new E("b", true, 0), new E("c", true, 0) };
        Assert.Equal((true, 1), Run(entries, 1, "b"));
        Assert.Equal(new[] { new E("a", true, 0), new E("c", true, 0) }, entries);
    }

    [Fact]
    public void EmptiedMapKeepsPlaceholderAndEmptiedCaravanIsDroppedAndRenumbered()
    {
        var entries = new List<E> { new E("a", true, 0), new E("b", false, 1), new E("c", false, 2) };
        Assert.Equal((true, 2), Run(entries, 3, "a", "b"));
        Assert.Equal(new[] { new E(null, true, 0), new E("c", false, 1) }, entries);
    }

    [Fact]
    public void EveryCaravanColonistHiddenLeavesAnEmptyBar()
    {
        var entries = new List<E> { new E("a", false, 0) };
        Assert.Equal((true, 0), Run(entries, 1, "a"));
        Assert.Empty(entries);
    }
}
