using System.Collections.Generic;
using BarGroups.Core;
using Xunit;

public class GroupRulesTests
{
    private class G : Group<string> { }

    private static G Make(params string[] members) => new G { members = new List<string>(members) };

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    public void OnlyLeftClickOnPlusCanMoveAnExistingMember(int button, bool creates)
    {
        var original = Make("Hollytops");
        var groups = new List<G> { original };
        if (GroupRules.CreatesGroup(button))
        {
            groups.Add(Make());
            GroupRules.Assign(groups, groups[1], new[] { "Hollytops" });
        }
        Assert.Equal(creates ? 2 : 1, groups.Count);
        Assert.Equal(!creates, original.members.Contains("Hollytops"));
    }

    [Fact]
    public void AssignMovesMemberOutOfOtherGroupsWithoutDuplicating()
    {
        var a = Make("x", "y");
        var b = Make("z");
        var groups = new List<G> { a, b };
        GroupRules.Assign(groups, b, new[] { "x", "z" });
        Assert.Equal(new[] { "y" }, a.members);
        Assert.Equal(new[] { "z", "x" }, b.members);
    }

    [Fact]
    public void RemoveTakesOnlyTheGivenMembers()
    {
        var a = Make("x", "y");
        GroupRules.Remove(a, new[] { "x", "absent" });
        Assert.Equal(new[] { "y" }, a.members);
    }

    [Fact]
    public void DeletedOrShownGroupsHideNobody()
    {
        var a = Make("x");
        var b = Make("y");
        a.hidden = true;
        var groups = new List<G> { a, b };
        Assert.Equal(new[] { "x" }, GroupRules.HiddenMembers<G, string>(groups));
        groups.Remove(a);
        Assert.Empty(GroupRules.HiddenMembers<G, string>(groups));
    }
}
