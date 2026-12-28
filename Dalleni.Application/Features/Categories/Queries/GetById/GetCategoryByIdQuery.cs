using AutoMapper;
using Dalleni.Application.DTOs.Responses.Categories;
using Dalleni.Application.DTOs.Responses.Tags;
using Dalleni.Domin.Helpers;
using Dalleni.Domin.Interfaces.Handlers;
using Dalleni.Domin.Interfaces.Repositories;
using Dalleni.Domin.ResponsePattern;
using MediatR;

namespace Dalleni.Application.Features.Categories.Queries.GetById;

public record GetCategoryByIdQuery(Guid Id) : IRequest<Response<CategoryDto>>;

public sealed class GetCategoryByIdQueryHandler(IUnitOfWork unitOfWork, IResponseHandler responseHandler, IMapper mapper)
    : IRequestHandler<GetCategoryByIdQuery, Response<CategoryDto>>
{
    public async Task<Response<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await unitOfWork.Categories.GetByIdAsync(request.Id, false, cancellationToken);
        return category is null
            ? responseHandler.NotFound<CategoryDto>(SystemMessages.NOT_FOUND)
            : responseHandler.Success(mapper.Map<CategoryDto>(category), SystemMessages.DATA_RETRIEVED);
    }
}
