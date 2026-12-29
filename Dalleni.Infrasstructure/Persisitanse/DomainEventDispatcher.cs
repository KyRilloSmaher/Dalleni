using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Dalleni.Domin.Models;
using Dalleni.Domin.Interfaces.Services;
using Dalleni.Application.Commans;
using Dalleni.Application.Common;
using Dalleni.Domin.DomainEvents;
using Dalleni.Domin.Models.Base;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dalleni.Infrastructure.Persisitanse
{
    public class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IMediator _mediator;
        private readonly IRewardService _rewards;
        private readonly ILogger<DomainEventDispatcher> _logger;

        public DomainEventDispatcher(
            IMediator mediator,
            IRewardService rewards,
            ILogger<DomainEventDispatcher> logger)
        {
            _mediator = mediator;
            _rewards = rewards;
            _logger = logger;
        }

        public async Task DispatchAsync(ApplicationDbContext context)
        {
            var domainEntities = context.ChangeTracker
                .Entries<DomainEntity>()
                .Where(x => x.Entity.DomainEvents.Any())
                .Select(x => x.Entity)
                .ToList();

            var domainEvents = domainEntities
                .SelectMany(x => x.DomainEvents)
                .ToList();

            foreach (var domainEvent in domainEvents)
            {
                var notification = Wrap(domainEvent);
                await _mediator.Publish(notification);
            }

            // The handlers above updated the counters: award anything now reached.
            var changedUsers = context.ChangeTracker
                .Entries<ApplicationUser>()
                .Where(x => x.State == EntityState.Modified)
                .Select(x => x.Entity.Id)
                .ToList();
            try
            {
                await _rewards.AwardAsync(changedUsers);
            }
            catch (Exception ex)
            {
                // A reward problem must never block the person's post or vote.
                _logger.LogError(ex, "Awarding rewards failed");
            }

            foreach (var entity in domainEntities)
            {
                entity.ClearDomainEvents();
            }
        }

        private static INotification Wrap(IDomainEvent domainEvent)
        {
            var type = typeof(DomainEventNotification<>)
                .MakeGenericType(domainEvent.GetType());

            return (INotification)Activator.CreateInstance(type, domainEvent)!;
        }
    }
}