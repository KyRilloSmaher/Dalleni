using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Services;
using Dalleni.Domin.ResponsePattern;
using Dalleni.Domin.Rewards;
using MediatR;

namespace Dalleni.Application.Features.Rewards;

/// <param name="Sync">Only true when people ask for their own rewards.</param>
public record GetRewardsQuery(Guid UserId, bool Sync) : IRequest<Response<RewardSummary>>;

public sealed class GetRewardsQueryHandler(IRewardService rewards, IResponseHandler responseHandler)
    : IRequestHandler<GetRewardsQuery, Response<RewardSummary>>
{
    public async Task<Response<RewardSummary>> Handle(GetRewardsQuery request, CancellationToken cancellationToken)
    {
        var summary = await rewards.GetAsync(request.UserId, request.Sync, cancellationToken);
        return summary is null
            ? responseHandler.NotFound<RewardSummary>(SystemMessages.NOT_FOUND)
            : responseHandler.Success(summary, SystemMessages.DATA_RETRIEVED);
    }
}
