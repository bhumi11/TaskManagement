using FluentValidation;

namespace TaskManagement.Command.Tasks;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Priority)
            .Must(p => TaskValidationRules.Priorities.Contains(p))
            .WithMessage("Priority must be Low, Medium or High.");
        RuleFor(x => x.DueDate)          // skipped when null
            .GreaterThan(_ => DateTime.UtcNow)
            .WithMessage("Due date must be in the future.");
    }
}