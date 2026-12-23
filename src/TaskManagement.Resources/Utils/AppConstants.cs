namespace TaskManagement.Resources.Utils;

public static class AppConstants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string User = "User";
    }

    public static class Policies
    {
        public const string AdminOnly = "AdminOnly";
        public const string HasUserId = "HasUserId";
        public const string Frontend = "Frontend";
    }
}