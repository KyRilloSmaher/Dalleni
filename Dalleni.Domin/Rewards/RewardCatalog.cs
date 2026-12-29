namespace Dalleni.Domin.Rewards;

public enum RewardMetric { Questions, Answers, AcceptedAnswers, Reputation }

public record RewardDefinition(string Code, RewardMetric Metric, int Goal, string TitleEn, string TitleAr);

public record RewardStats(int Questions, int Answers, int AcceptedAnswers, int Reputation)
{
    public int Get(RewardMetric metric) => metric switch
    {
        RewardMetric.Questions => Questions,
        RewardMetric.Answers => Answers,
        RewardMetric.AcceptedAnswers => AcceptedAnswers,
        _ => Reputation
    };
}

public record RewardProgress(string Code, string TitleEn, string TitleAr, int Current, int Goal, DateTime? EarnedAt);

public record RewardLevel(int Number, string TitleEn, string TitleAr, int Reputation, int? NextAt);

public record RewardSummary(RewardLevel Level, int EarnedCount, IReadOnlyList<RewardProgress> Rewards);

/// <summary>The single definition of every badge and level.</summary>
public static class RewardCatalog
{
    public static readonly IReadOnlyList<RewardDefinition> All =
    [
        new("first-question", RewardMetric.Questions, 1, "First question", "أول سؤال"),
        new("curious", RewardMetric.Questions, 10, "Curious: 10 questions", "فضولي: 10 أسئلة"),
        new("first-answer", RewardMetric.Answers, 1, "First answer", "أول إجابة"),
        new("helper", RewardMetric.Answers, 10, "Helper: 10 answers", "مساعد: 10 إجابات"),
        new("problem-solver", RewardMetric.AcceptedAnswers, 1, "Problem solver", "حلّال المشاكل"),
        new("mentor", RewardMetric.AcceptedAnswers, 10, "Mentor: 10 accepted answers", "مرشد: 10 إجابات مقبولة"),
        new("trusted", RewardMetric.Reputation, 100, "Trusted: 100 reputation", "موثوق: 100 سمعة"),
        new("expert", RewardMetric.Reputation, 500, "Expert: 500 reputation", "خبير: 500 سمعة")
    ];

    private static readonly (int From, string En, string Ar)[] Levels =
    [
        (0, "Newcomer", "مبتدئ"),
        (50, "Contributor", "مساهم"),
        (200, "Trusted member", "عضو موثوق"),
        (500, "Expert", "خبير")
    ];

    public static RewardLevel LevelFor(int reputation)
    {
        var index = 0;
        while (index + 1 < Levels.Length && reputation >= Levels[index + 1].From) index++;
        int? next = index + 1 < Levels.Length ? Levels[index + 1].From : null;
        return new(index + 1, Levels[index].En, Levels[index].Ar, reputation, next);
    }

    /// <summary>Badges reached by these stats that have not been awarded yet.</summary>
    public static IReadOnlyList<RewardDefinition> NewlyEarned(RewardStats stats, IReadOnlySet<string> owned) =>
        All.Where(r => !owned.Contains(r.Code) && stats.Get(r.Metric) >= r.Goal).ToList();

    /// <summary>Earned badges stay earned even if the underlying number drops.</summary>
    public static RewardSummary Summarize(RewardStats stats, IReadOnlyDictionary<string, DateTime> earned)
    {
        var rewards = All.Select(r =>
        {
            var has = earned.TryGetValue(r.Code, out var at);
            var current = has ? r.Goal : Math.Clamp(stats.Get(r.Metric), 0, r.Goal);
            return new RewardProgress(r.Code, r.TitleEn, r.TitleAr, current, r.Goal, has ? at : null);
        }).ToList();

        return new(LevelFor(stats.Reputation), rewards.Count(r => r.EarnedAt != null), rewards);
    }
}
