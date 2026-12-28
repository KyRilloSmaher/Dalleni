using Dalleni.Domin.Helpers;
using Dalleni.Application.DTOs.Requests.Base;
using Dalleni.Application.DTOs.Responses.Questions;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Questions.Queries.GetPagedQuestions
{
    public record GetPagedQuestionsQuery(PagedRequest request,Guid UserId, FeedSort Sort = FeedSort.Hot) : IRequest<Response<PaginatedResult<QuestionSummaryDto>>>;
}
