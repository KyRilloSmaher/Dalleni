using Dalleni.Domin.Helpers;
using Xunit;

namespace Dalleni.UnitTests.Modules.Questions;

public class FeedRankingTests
{
    private static readonly DateTime Now = FeedRanking.Epoch.AddDays(100);

    [Fact]
    public void NewerQuestion_BeatsOlderOne_WithSameEngagement() =>
        Assert.True(FeedRanking.Hot(10, Now, false) > FeedRanking.Hot(10, Now.AddDays(-1), false));

    [Fact]
    public void FreshQuestion_BeatsMonthOldViralOne() =>
        Assert.True(FeedRanking.Hot(0, Now, false) > FeedRanking.Hot(5000, Now.AddDays(-30), false));

    [Fact]
    public void Engagement_Wins_AmongRecentQuestions() =>
        Assert.True(FeedRanking.Hot(100, Now.AddHours(-12), false) > FeedRanking.Hot(1, Now, false));

    [Fact]
    public void ClosedQuestion_RanksLower() =>
        Assert.True(FeedRanking.Hot(10, Now, false) > FeedRanking.Hot(10, Now, true));

    [Fact]
    public void Points_CountAnswersAndAcceptedBonus() =>
        Assert.Equal(2 * 2 - 2 + 3 * 3 + 1 + 5, FeedRanking.Points(2, 1, 3, 25, true));
}
