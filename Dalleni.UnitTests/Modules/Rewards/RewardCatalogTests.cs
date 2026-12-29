using Dalleni.Domin.Rewards;
using Xunit;

namespace Dalleni.UnitTests.Modules.Rewards;

public class RewardCatalogTests
{
    private static readonly HashSet<string> None = [];

    [Fact]
    public void AwardsOnlyReachedBadges() =>
        Assert.Equal(1, RewardCatalog.NewlyEarned(new RewardStats(1, 0, 0, 0), None).Count);

    [Fact]
    public void DoesNotAwardTwice() =>
        Assert.Equal(0, RewardCatalog.NewlyEarned(new RewardStats(1, 0, 0, 0), new HashSet<string> { "first-question" }).Count);

    [Fact]
    public void EarnedBadgeSurvivesReputationDrop()
    {
        var earned = new Dictionary<string, DateTime> { ["trusted"] = DateTime.UtcNow };
        var summary = RewardCatalog.Summarize(new RewardStats(0, 0, 0, 10), earned);
        Assert.Equal(1, summary.EarnedCount);
    }

    [Fact]
    public void LevelsFollowReputation()
    {
        Assert.Equal(1, RewardCatalog.LevelFor(49).Number);
        Assert.Equal(2, RewardCatalog.LevelFor(50).Number);
        Assert.Equal(4, RewardCatalog.LevelFor(9999).Number);
    }
}
