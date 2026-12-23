using FluentValidation;

namespace TaskManagement.Command.Tasks;

public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Priority)
            .Must(p => TaskValidationRules.Priorities.Contains(p))
            .WithMessage("Priority must be Low, Medium or High.");
        RuleFor(x => x.Status)
            .Must(s => TaskValidationRules.Statuses.Contains(s))
            .WithMessage("Status must be Todo, InProgress or Done.");
    }
}