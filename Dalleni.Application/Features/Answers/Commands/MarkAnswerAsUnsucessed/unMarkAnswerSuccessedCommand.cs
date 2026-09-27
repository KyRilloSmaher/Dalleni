
using Dalleni.Application.DTOs.Responses.Answers;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Answers.Commands.UnmarkAnswerAsSuccessed
{
    public record MarkAnswerAsUnsucessedCommand (Guid id , Guid userId): IRequest<Response<NewMarkAnswerAsSuccessorNotResponse>>;

}