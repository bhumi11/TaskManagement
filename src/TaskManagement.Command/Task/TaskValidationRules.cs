namespace TaskManagement.Command.Tasks;

public static class TaskValidationRules
{
    public static readonly string[] Statuses = ["Todo", "InProgress", "Done"];
    public static readonly string[] Priorities = ["Low", "Medium", "High"];
}