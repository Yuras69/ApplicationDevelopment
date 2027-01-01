using System.ComponentModel.DataAnnotations;

namespace GradeManager.Core.Models;

public class Subject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a subject code.")]
    [StringLength(15, ErrorMessage = "Keep the code to 15 characters or fewer.")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Enter a subject name.")]
    [StringLength(100, ErrorMessage = "Keep the name to 100 characters or fewer.")]
    public string Name { get; set; } = "";

    [Range(1, 60, ErrorMessage = "Credit hours must be between 1 and 60.")]
    public int CreditHours { get; set; } = 3;

    [Range(1, int.MaxValue, ErrorMessage = "Choose a programme.")]
    public int ProgrammeId { get; set; }

    [Range(1, AcademicRules.MaximumSemester, ErrorMessage = "Choose a semester.")]
    public int Semester { get; set; } = 1;

    public List<AssessmentComponent> Components { get; set; } = [];

    /// <summary>Filled in by queries that join the Programme table. Never saved.</summary>
    public string ProgrammeCode { get; set; } = "";

    public int TotalWeighting => Components.Sum(component => component.Weighting);
}
