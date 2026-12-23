using FluentValidation;
using MediatR;
// FluentValidation has its own ValidationException, so say which one we mean
using ValidationException = TaskManagement.Resources.Exceptions.ValidationException;

namespace TaskManagement.Command.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // 1. Run every validator for this request and collect all errors
        var failures = new List<FluentValidation.Results.ValidationFailure>();
        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(request, cancellationToken);
            failures.AddRange(result.Errors);
        }

        // 2. Any errors: stop here, the handler never runs
        if (failures.Count > 0)
        {
            var errors = failures
                .GroupBy(f => f.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray());
            throw new ValidationException(errors);
        }

        // 3. All good: continue to the handler
        return await next();
    }
}