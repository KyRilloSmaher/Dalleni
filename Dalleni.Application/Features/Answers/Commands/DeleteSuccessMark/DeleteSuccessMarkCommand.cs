using Dalleni.Domin.Enums;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Answers.Commands.DeleteSuccessMark
{
    public record DeleteSuccessMarkCommand(Guid UserId , Guid recordId ) : IRequest<Response<bool>>;
}
