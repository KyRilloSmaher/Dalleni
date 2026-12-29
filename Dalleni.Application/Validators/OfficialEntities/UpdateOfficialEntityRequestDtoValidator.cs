using Dalleni.Application.DTOs.Requests.OfficialEntities;
using FluentValidation;

namespace Dalleni.Application.Validators.OfficialEntities;

public class UpdateOfficialEntityRequestDtoValidator : AbstractValidator<UpdateOfficialEntityRequestDto>
{
    public UpdateOfficialEntityRequestDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.WebsiteUrl)
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                         && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .When(x => !string.IsNullOrWhiteSpace(x.WebsiteUrl))
            .WithMessage("Website must be an http or https address.");
    }
}
