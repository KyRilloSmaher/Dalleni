namespace Dalleni.Domin.Helpers;

public enum FeedSort { Hot, New, Top, Unanswered }

/// <summary>
/// "Hot" ranking: log10(engagement) + age bonus.
/// The value depends only on the question, never on "now", so the order does not
/// drift between page requests and no background job has to re-score rows.
/// </summary>
public static class FeedRanking
{
    public const int UpVoteWeight = 2;
    public const int DownVoteWeight = 2;
    public const int AnswerWeight = 3;
    public const int ViewsPerPoint = 20;
    public const int AcceptedBonus = 5;

    /// <summary>A question this much newer ties with one that has 10x the engagement.</summary>
    public const double DecaySeconds = 2 * 24 * 60 * 60;

    /// <summary>Closed questions rank as if they were about two days older.</summary>
    public const double ClosedPenalty = 1.0;

    public static readonly DateTime Epoch = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static int Points(int upVotes, int downVotes, int answers, int views, bool hasAccepted) =>
        upVotes * UpVoteWeight
        - downVotes * DownVoteWeight
        + answers * AnswerWeight
        + views / ViewsPerPoint
        + (hasAccepted ? AcceptedBonus : 0);

    /// <summary>In-memory equivalent of the SQL ordering in QuestionRepository.</summary>
    public static double Hot(int points, DateTime createdAtUtc, bool isClosed) =>
        Math.Log10(points < 1 ? 1 : points)
        + (createdAtUtc - Epoch).TotalSeconds / DecaySeconds
        - (isClosed ? ClosedPenalty : 0);
}
