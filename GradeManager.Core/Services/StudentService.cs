using GradeManager.Core.Data;
using GradeManager.Core.Models;

namespace GradeManager.Core.Services;

public class StudentService(IStudentRepository students)
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47];
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];

    public PagedResult<Student> Search(StudentFilter filter, int page, int pageSize) =>
        students.Search(filter, page, pageSize);

    public List<ClassCount> CountByClass(bool? isActive) => students.CountByClass(isActive);

    public Student Get(int id) =>
        students.Get(id) ?? throw new AppException("That student no longer exists.");

    public void Save(Student student)
    {
        student.StudentNumber = student.StudentNumber.Trim();
        student.FullName = student.FullName.Trim();
        ModelValidator.Check(student);
        CheckPhoto(student.Photo);

        if (students.NumberExists(student.StudentNumber, student.Id))
        {
            throw new AppException($"Student ID {student.StudentNumber} is already in use.");
        }
        students.Save(student);
    }

    /// <summary>Hides a student from the active list but keeps the full record.</summary>
    public void SetActive(int id, bool isActive) => students.SetActive(id, isActive);

    public void Delete(int id) => students.Delete(id);

    /// <summary>
    /// Checks the first bytes of the file rather than its name, because a file
    /// extension can be changed to anything.
    /// </summary>
    public static void CheckPhoto(byte[]? photo)
    {
        if (photo is null)
        {
            return;
        }
        if (photo.Length > AcademicRules.MaximumPhotoBytes)
        {
            throw new AppException("Choose a photo smaller than 2 MB.");
        }
        if (PhotoType(photo) is null)
        {
            throw new AppException("Choose a PNG or JPEG photo.");
        }
    }

    public static string? PhotoType(byte[] photo) =>
        photo.AsSpan().StartsWith(PngSignature) ? "image/png"
        : photo.AsSpan().StartsWith(JpegSignature) ? "image/jpeg"
        : null;
}
