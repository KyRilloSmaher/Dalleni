using Dalleni.Domin.Rewards;

namespace Dalleni.Domin.Interfaces.Services;

public interface IRewardService
{
    /// <summary>
    /// The user's level and badge progress, or null if the user does not exist.
    /// With <paramref name="sync"/>, badges already reached are stored first.
    /// </summary>
    Task<RewardSummary?> GetAsync(Guid userId, bool sync, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds badges and notifications for these users. The caller saves changes.
    /// </summary>
    Task AwardAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);
}
