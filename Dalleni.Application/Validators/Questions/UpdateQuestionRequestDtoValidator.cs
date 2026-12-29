using Dalleni.Application.DTOs.Requests.Questions;
using FluentValidation;

namespace Dalleni.Application.Validators.Questions;

public class UpdateQuestionRequestDtoValidator : AbstractValidator<UpdateQuestionRequestDto>
{
    public UpdateQuestionRequestDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty().MinimumLength(20);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}
