namespace TaskManagement.Resources.Exceptions;

public class ValidationException(IDictionary<string, string[]> errors)
    : Exception("One or more validation errors occurred.")
{
    // Example: { "Name": ["'Name' must not be empty."] }
    public IDictionary<string, string[]> Errors { get; } = errors;
}