namespace QuestionBank.Api.Common.Auth;

public static class Roles
{
    public const string Student = "Student";
    public const string Moderator = "Moderator";
    public const string Admin = "Admin";

    /// <summary>Moderators can do everything a student can.</summary>
    public const string AnyUser = $"{Student},{Moderator},{Admin}";
}
