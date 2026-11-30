namespace AbsenceManagementSystem.Common.RoleConstraints;

public class RoleConstraint
{
    public const string Administrator = "Administrator";

    public const string User = "User";

    public const string Teacher = "Teacher";

    public const string Director = "Director";

    public const string Parent = "Parent";

    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly(new string[]
    {
        Administrator,
        User,
        Teacher,
        Director,
        Parent,
    });

}