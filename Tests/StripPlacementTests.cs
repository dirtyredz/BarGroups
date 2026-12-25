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
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, 48, new float[] { 56, 56 });
        Assert.Equal((700f, 21f), (p.Left(0), p.Top(0)));
        Assert.Equal(812, p.Left(1) + p.size + StripPlacement.Overhang);
        Assert.True(p.Left(1) - p.Left(0) > p.size + 2 * StripPlacement.Overhang);
    }

    [Fact]
    public void GoesBelowPortraitLabelsIfNoCellFits()
    {
        var p = StripPlacement.Choose(761, 21, 260, 110, 812, 760, 48, new float[] { 56 });
        Assert.Equal((260f, 110f), (p.Left(0), p.Top(0)));
    }

    [Fact]
    public void ThreeGroupsAndPlusFitInOneColumnAtDoubleSizeOn1024By768()
    {
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, StripPlacement.ButtonSize(48, 200),
            new float[] { 104, 104, 104, 104 });
        Assert.Equal(p.Left(0), p.Left(1));
        Assert.Equal(21, p.Top(0));
        for (int i = 0; i < 3; i++)
        {
            float label = p.Top(i) + StripPlacement.NameOffset(p.size);
            Assert.True(label > p.Top(i) + p.size);
            Assert.True(label + StripPlacement.NameHeight < p.Top(i + 1));
        }
        Assert.True(p.Top(3) + p.size <= 768);
        Assert.True(p.Left(3) + p.size <= 812);
    }

    [Fact]
    public void SixGroupsAndPlusStayOnScreenAtDoubleSizeOn1024By768()
    {
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, StripPlacement.ButtonSize(48, 200),
            new float[] { 104, 104, 104, 104, 104, 104, 104 });
        Assert.Equal(96, p.size);
        for (int i = 0; i < 7; i++)
        {
            Assert.True(p.Left(i) + p.size <= 812);
            Assert.True(p.Top(i) + p.size <= 768, $"item {i} at y={p.Top(i)}");
        }
    }

    [Fact]
    public void ReducedPortraitLeavesRoomForMeasuredLabel()
    {
        const float size = 30, measured = 52;
        var p = StripPlacement.Choose(700, 21, 330, 110, 820, 760, size,
            new[] { StripPlacement.Width(size, measured), StripPlacement.Width(size, measured), StripPlacement.Width(size, 0) });
        Assert.Equal(60, StripPlacement.Width(size, measured));
        Assert.True(p.Left(1) - p.Left(0) >= measured + 8);
        Assert.Equal(21, p.Top(1));
        Assert.True(p.Top(2) > p.Top(1));
    }

    [Fact]
    public void LongNameWidensOnlyItsCellAndForcesBelowBarFallback()
    {
        float wide = StripPlacement.Width(30, 300);
        Assert.Equal(120, wide);
        var p = StripPlacement.Choose(700, 21, 330, 110, 812, 760, 30,
            new[] { wide, StripPlacement.Width(30, 12), StripPlacement.Width(30, 0) });
        Assert.Equal(110, p.Top(0));
        Assert.Equal(326, p.Left(0) + 15 - wide / 2);
        Assert.Equal(454, p.Left(1));
        Assert.Equal(496, p.Left(2));
    }

    [Fact]
    public void CrowdedRowsKeepPlusOnScreenWithoutShrinkingTiles()
    {
        var widths = new float[] { 120, 120, 120, 120, 120, 104 };
        var p = StripPlacement.Choose(320, 21, 120, 110, 340, 362, 96, widths);
        Assert.True(p.Top(5) + p.size <= 362);
        Assert.Equal(110, p.LabelWidth(0));
        Assert.Equal(104, p.LabelWidth(5));
        Assert.True(p.Left(2) + (p.size + p.LabelWidth(2)) / 2 <= 340);
        Assert.Equal(96, p.size);
    }
}
