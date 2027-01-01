using System.ComponentModel.DataAnnotations;

namespace GradeManager.Core.Models;

public class Student : IValidatableObject
{
    private string? _email;
    private string? _phone;

    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a student ID.")]
    [StringLength(20, ErrorMessage = "Keep the student ID to 20 characters or fewer.")]
    public string StudentNumber { get; set; } = "";

    [Required(ErrorMessage = "Enter the student's full name.")]
    [StringLength(100, ErrorMessage = "Keep the name to 100 characters or fewer.")]
    public string FullName { get; set; } = "";

    // An empty text box becomes null, so that optional fields pass validation.
    [EmailAddress(ErrorMessage = "Enter a valid email address, such as name@example.com.")]
    public string? Email
    {
        get => _email;
        set => _email = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    [RegularExpression(@"\+?[0-9 \-]{7,20}", ErrorMessage = "Enter a valid phone number.")]
    public string? Phone
    {
        get => _phone;
        set => _phone = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public DateOnly? DateOfBirth { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a programme.")]
    public int ProgrammeId { get; set; }

    [Range(1, AcademicRules.MaximumSemester, ErrorMessage = "Choose a semester.")]
    public int Semester { get; set; } = 1;

    public byte[]? Photo { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>Filled in by queries that join the Programme table. Never saved.</summary>
    public string ProgrammeCode { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (DateOfBirth > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "Date of birth cannot be in the future.", [nameof(DateOfBirth)]);
        }
    }
}
