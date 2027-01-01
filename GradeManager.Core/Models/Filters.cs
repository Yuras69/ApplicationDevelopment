namespace GradeManager.Core.Models;

/// <summary>Search and filter choices for the student list. Null means "any".</summary>
public record StudentFilter(
    string Search = "", int? ProgrammeId = null, int? Semester = null, bool? IsActive = null);

/// <summary>Search and filter choices for the subject list. Null means "any".</summary>
public record SubjectFilter(
    string Search = "", int? ProgrammeId = null, int? Semester = null);
