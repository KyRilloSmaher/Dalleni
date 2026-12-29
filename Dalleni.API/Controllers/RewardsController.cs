using Dalleni.API.Bases;
using Dalleni.Application.DTOs.Requests.Base;
using Dalleni.Application.DTOs.Responses.Notifications;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.ResponsePattern;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Dalleni.Application.Features.Rewards;

namespace Dalleni.API.Controllers;

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[ApiController]
public class RewardsController : BaseController
{
    public RewardsController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet(APIROUTES.Rewards.Mine)]
    public async Task<IActionResult> GetMineAsync()
        => FinalResponse(await _mediator.Send(new GetRewardsQuery(GetCurrentUserId(), Sync: true)));

    [HttpGet(APIROUTES.Rewards.ByUser)]
    public async Task<IActionResult> GetByUserAsync([FromRoute] Guid id)
        => FinalResponse(await _mediator.Send(new GetRewardsQuery(id, Sync: false)));
}
