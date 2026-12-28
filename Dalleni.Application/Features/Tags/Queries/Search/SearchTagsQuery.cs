using AutoMapper;
using Dalleni.Application.DTOs.Responses.Categories;
using Dalleni.Application.DTOs.Responses.Tags;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Tags.Queries.Search;

public record SearchTagsQuery(string Keyword) : IRequest<Response<IEnumerable<TagDto>>>;

public sealed class SearchTagsQueryHandler(IUnitOfWork unitOfWork, IResponseHandler responseHandler)
    : IRequestHandler<SearchTagsQuery, Response<IEnumerable<TagDto>>>
{
    public async Task<Response<IEnumerable<TagDto>>> Handle(SearchTagsQuery request, CancellationToken cancellationToken)
    {
        var keyword = request.Keyword?.Trim();
        if (string.IsNullOrEmpty(keyword) || keyword.Length > 50)
            return responseHandler.BadRequest<IEnumerable<TagDto>>(SystemMessages.BAD_REQUEST);

        var tags = await unitOfWork.Tags.SearchAsync(keyword, cancellationToken);
        return responseHandler.Success<IEnumerable<TagDto>>(
            tags.Take(20).Select(t => new TagDto { Id = t.Id, Name = t.Name }).ToList(),
            SystemMessages.DATA_RETRIEVED);
    }
}
