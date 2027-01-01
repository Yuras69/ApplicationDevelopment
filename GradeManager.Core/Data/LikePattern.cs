namespace GradeManager.Core.Data;

public static class LikePattern
{
    /// <summary>
    /// Builds a "contains" pattern for LIKE ... ESCAPE '\', so that a typed % or _
    /// is searched for as an ordinary character.
    /// </summary>
    public static string Contains(string text) =>
        "%" + text.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_") + "%";
}
