using Dalleni.Application.DTOs.Requests.OfficialEntities;
using FluentValidation;

namespace Dalleni.Application.Validators.OfficialEntities;

public class InviteEntityMemberRequestDtoValidator : AbstractValidator<InviteEntityMemberRequestDto>
{
    public InviteEntityMemberRequestDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Role).IsInEnum();
    }
}
