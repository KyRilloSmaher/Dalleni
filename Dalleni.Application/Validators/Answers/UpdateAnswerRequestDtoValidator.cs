using Dalleni.Application.DTOs.Requests.Answers;
using FluentValidation;

namespace Dalleni.Application.Validators.Answers;

public class UpdateAnswerRequestDtoValidator : AbstractValidator<UpdateAnswerRequestDto>
{
    public UpdateAnswerRequestDtoValidator()
    {
        RuleFor(x => x.Content).NotEmpty().MaximumLength(10000);
    }
}
