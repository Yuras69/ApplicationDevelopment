namespace GradeManager.Core.Models;

/// <summary>Limits shared by validation, the database and the screens.</summary>
public static class AcademicRules
{
    public const int MaximumSemester = 8;
    public const int RequiredWeighting = 100;
    public const int MaximumPhotoBytes = 2 * 1024 * 1024;
}
