using FluentValidation;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Validators;

public sealed class TaskQueryDtoValidator : AbstractValidator<TaskQueryDto>
{
    public TaskQueryDtoValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Text)
            .MaximumLength(200)
            .When(x => x.Text is not null);

        RuleFor(x => x.Status)
            .IsInEnum()
            .When(x => x.Status is not null);
    }
}

