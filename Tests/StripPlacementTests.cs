using BarGroups.Core;
using Xunit;

public class StripPlacementTests
{
    [Fact]
    public void SitsBesideTheBarAndStopsAtTheRightLimit()
    {
        var p = StripPlacement.Choose(695f, 21f, 330f, 100f, 812f, 34f);
        Assert.Equal((695f, 21f, 3), (p.x, p.y, p.columns));
        Assert.True(p.x + p.columns * 34f <= 812f);
    }

    [Fact]
    public void GoesUnderTheBarWhenNoCellFitsBesideIt()
    {
        var p = StripPlacement.Choose(786f, 21f, 260f, 100f, 812f, 34f);
        Assert.Equal((260f, 100f, 16), (p.x, p.y, p.columns));
    }
}
