namespace GradeManager.Core.Models;

/// <summary>How many students or subjects one semester of a programme has.</summary>
public record ClassCount(int ProgrammeId, int Semester, int Count);

/// <summary>The class picked in the index. Null means every programme or every semester.</summary>
public record ClassSelection(int? ProgrammeId = null, int? Semester = null);
