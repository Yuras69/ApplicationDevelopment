using System.ComponentModel.DataAnnotations;

namespace GradeManager.Core.Models;

/// <summary>One assessed part of a subject, such as Coursework or Unseen Exam.</summary>
public class AssessmentComponent
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Every assessment component needs a name.")]
    [StringLength(50, ErrorMessage = "Keep component names to 50 characters or fewer.")]
    public string Name { get; set; } = "";

    [Range(1, 1000, ErrorMessage = "Maximum marks must be between 1 and 1000.")]
    public int MaximumMarks { get; set; } = 100;

    /// <summary>Share of the subject total, as a whole percentage.</summary>
    [Range(1, 100, ErrorMessage = "Each weighting must be between 1% and 100%.")]
    public int Weighting { get; set; }
}
