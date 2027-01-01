using System.ComponentModel.DataAnnotations;

namespace GradeManager.Core.Models;

/// <summary>An academic programme, such as BSc (Hons) Computing.</summary>
public class Programme
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a programme code.")]
    [StringLength(15, ErrorMessage = "Keep the code to 15 characters or fewer.")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Enter a programme name.")]
    [StringLength(100, ErrorMessage = "Keep the name to 100 characters or fewer.")]
    public string Name { get; set; } = "";
}
