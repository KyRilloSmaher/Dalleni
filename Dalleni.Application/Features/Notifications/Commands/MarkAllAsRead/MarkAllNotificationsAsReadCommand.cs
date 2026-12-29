using AutoMapper;
using Dalleni.Application.DTOs.Responses.Categories;
using Dalleni.Application.DTOs.Responses.Tags;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Notifications.Commands.MarkAllAsRead;

public record MarkAllNotificationsAsReadCommand(Guid UserId) : IRequest<Response<int>>;

public sealed class MarkAllNotificationsAsReadCommandHandler(IUnitOfWork unitOfWork, IResponseHandler responseHandler)
    : IRequestHandler<MarkAllNotificationsAsReadCommand, Response<int>>
{
    public async Task<Response<int>> Handle(MarkAllNotificationsAsReadCommand request, CancellationToken cancellationToken)
    {
        var unreadIds = (await unitOfWork.Notifications
            .GetUnreadByRecipientIdAsync(request.UserId, cancellationToken))
            .Select(n => n.Id)
            .ToList();
        foreach (var id in unreadIds)
        {
            var notification = await unitOfWork.Notifications.GetByIdAsync(id, true, cancellationToken);
            notification?.MarkAsRead();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return responseHandler.Success(unreadIds.Count, SystemMessages.RECORD_UPDATED);
    }
}
