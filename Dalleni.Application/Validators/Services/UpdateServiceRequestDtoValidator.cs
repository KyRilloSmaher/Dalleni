using Dalleni.Application.DTOs.Requests.Services;
using FluentValidation;

namespace Dalleni.Application.Validators.Services;

public class UpdateServiceRequestDtoValidator : AbstractValidator<UpdateServiceRequestDto>
{
    public UpdateServiceRequestDtoValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.OfficialEntityId).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.RequiredDocuments).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Fees).GreaterThanOrEqualTo(0).When(x => x.Fees.HasValue);
    }
}
