using Dalleni.Application.Services.Notifications;
using Dalleni.Domin.Enums;
using Dalleni.Domin.Interfaces.Services;
using Dalleni.Domin.Models;
using Dalleni.Domin.Rewards;
using Dalleni.Infrastructure.Persisitanse;
using Microsoft.EntityFrameworkCore;

namespace Dalleni.Infrastructure.Services;

public class RewardService(ApplicationDbContext context, INotificationService notifications) : IRewardService
{
    public async Task<RewardSummary?> GetAsync(Guid userId, bool sync, CancellationToken cancellationToken = default)
    {
        var stats = await StatsAsync(userId, cancellationToken);
        if (stats is null) return null;

        var earned = await context.Set<UserReward>()
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .ToDictionaryAsync(r => r.Code, r => r.EarnedAt, cancellationToken);

        if (sync)
        {
            // Backfill for existing users: stored quietly, without notifications.
            var missing = RewardCatalog.NewlyEarned(stats, earned.Keys.ToHashSet());
            foreach (var definition in missing)
            {
                var reward = new UserReward(userId, definition.Code);
                context.Add(reward);
                earned[reward.Code] = reward.EarnedAt;
            }

            if (missing.Count > 0) await context.SaveChangesAsync(cancellationToken);
        }

        return RewardCatalog.Summarize(stats, earned);
    }

    public async Task AwardAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
    {
        foreach (var userId in userIds)
        {
            // Read the tracked user so unsaved counter changes are included.
            var user = context.Users.Local.FirstOrDefault(u => u.Id == userId);
            if (user is null) continue;

            var stats = new RewardStats(user.QuestionsCount, user.AnswersCount, user.AcceptedAnswersCount, user.Reputation);
            var owned = (await context.Set<UserReward>()
                    .Where(r => r.UserId == userId)
                    .Select(r => r.Code)
                    .ToListAsync(cancellationToken))
                .ToHashSet();

            foreach (var definition in RewardCatalog.NewlyEarned(stats, owned))
            {
                context.Add(new UserReward(userId, definition.Code));
                await notifications.CreateAsync(
                    recipientId: userId,
                    actorId: null,
                    type: NotificationType.System,
                    entityType: NotificationEntityType.System,
                    entityId: null,
                    channels: NotificationChannel.InApp | NotificationChannel.Push,
                    title: "New badge earned",
                    message: $"{definition.TitleEn} · {definition.TitleAr}",
                    cancellationToken);
            }
        }
    }

    private Task<RewardStats?> StatsAsync(Guid userId, CancellationToken cancellationToken) =>
        context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new RewardStats(u.QuestionsCount, u.AnswersCount, u.AcceptedAnswersCount, u.Reputation))
            .FirstOrDefaultAsync(cancellationToken)!;
}
