namespace TaskManagement.Resources.Exceptions;

public class ForbiddenException(string message) : Exception(message);