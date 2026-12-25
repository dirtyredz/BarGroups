using BarGroups.Core;
using Xunit;

public class StripPlacementTests
{
    [Theory]
    [InlineData(0, 100)]
    [InlineData(104, 100)]
    [InlineData(105, 110)]
    [InlineData(153, 150)]
    [InlineData(999, 200)]
    public void SettingsSnapAndClamp(int input, int expected) =>
        Assert.Equal(expected, StripPlacement.Snap(input));

    [Theory]
    [InlineData(1, 100, 48)]
    [InlineData(0.75f, 150, 54)]
    [InlineData(0.625f, 200, 60)]
    public void UsesAlreadyScaledPortrait(float scale, int percent, float expected) =>
        Assert.Equal(expected, StripPlacement.ButtonSize(48 * scale, percent));

    [Fact]
    public void ExactFitIncludesNameAndKeepsClearOfHelper()
    {
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, 48, 2);
        Assert.Equal((700f, 21f, 2), (p.x, p.y, p.columns));
        Assert.Equal(812, p.Left(1) + p.size + StripPlacement.Overhang);
        Assert.True(p.Left(1) - p.Left(0) > p.size + 2 * StripPlacement.Overhang);
    }

    [Fact]
    public void GoesBelowPortraitLabelsIfNoCellFits()
    {
        var p = StripPlacement.Choose(761, 21, 260, 110, 812, 760, 48, 1);
        Assert.Equal((260f, 110f, 9), (p.x, p.y, p.columns));
    }

    [Fact]
    public void ThreeGroupsAndPlusFitInOneColumnAtDoubleSizeOn1024By768()
    {
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, StripPlacement.ButtonSize(48, 200), 4);
        Assert.Equal(1, p.columns);
        Assert.Equal(21, p.Top(0));
        for (int i = 0; i < 3; i++)
        {
            float toggle = p.Top(i) + StripPlacement.ToggleOffset(p.size);
            Assert.True(toggle > p.Top(i) + p.size);
            Assert.True(toggle + StripPlacement.ToggleHeight < p.Top(i + 1));
        }
        Assert.True(p.Top(3) + p.size <= 768);
        Assert.True(p.Left(3) + p.size <= 812);
    }

    [Fact]
    public void SixGroupsAndPlusStayOnScreenAtDoubleSizeOn1024By768()
    {
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, StripPlacement.ButtonSize(48, 200), 7);
        Assert.Equal(96, p.size);
        for (int i = 0; i < 7; i++)
        {
            Assert.True(p.Left(i) + p.size <= 812);
            Assert.True(p.Top(i) + p.size <= 768, $"item {i} at y={p.Top(i)}");
        }
    }
}
