using BarGroups.Core;
using Xunit;

public class GroupAppearanceTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Obsolete")]
    public void MissingOrUnknownIconUsesTheNameInitial(string key)
    {
        Assert.Null(GroupAppearance.Resolve(key));
        Assert.Equal("G", GroupAppearance.Initial(" guard"));
        Assert.Equal("?", GroupAppearance.Initial(null));
    }
}
