using System.Globalization;
using GradeManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace GradeManager.Core.Data;

public class StudentRepository(Database database) : IStudentRepository
{
    private const string DateFormat = "yyyy-MM-dd";

    private const string Columns =
        """
        s.Id, s.StudentNumber, s.FullName, s.Email, s.Phone, s.DateOfBirth,
        s.ProgrammeId, s.Semester, s.IsActive, p.Code
        """;

    private const string MatchingStudents =
        """
        FROM Student s
        JOIN Programme p ON p.Id = s.ProgrammeId
        WHERE (s.FullName LIKE @search ESCAPE '\'
               OR s.StudentNumber LIKE @search ESCAPE '\'
               OR p.Code LIKE @search ESCAPE '\'
               OR p.Name LIKE @search ESCAPE '\')
          AND (@programmeId IS NULL OR s.ProgrammeId = @programmeId)
          AND (@semester IS NULL OR s.Semester = @semester)
          AND (@isActive IS NULL OR s.IsActive = @isActive)
        """;

    /// <summary>
    /// Returns one page of students. SQLite does the paging, and photos are left out,
    /// so a long list stays quick to load.
    /// </summary>
    public PagedResult<Student> Search(StudentFilter filter, int page, int pageSize)
    {
        (string, object?)[] parameters =
        [
            ("@search", LikePattern.Contains(filter.Search)),
            ("@programmeId", filter.ProgrammeId),
            ("@semester", filter.Semester),
            ("@isActive", ToFlag(filter.IsActive))
        ];

        var total = database.Count($"SELECT COUNT(*) {MatchingStudents}", parameters);
        var students = database.Query(
            $"""
            SELECT {Columns} {MatchingStudents}
            ORDER BY s.FullName COLLATE NOCASE, s.Id
            LIMIT @limit OFFSET @offset
            """,
            ReadStudent,
            [.. parameters, ("@limit", pageSize), ("@offset", (page - 1) * pageSize)]);

        return new PagedResult<Student>(students, total, page, pageSize);
    }

    /// <summary>Counts the students in every class with one grouped query.</summary>
    public List<ClassCount> CountByClass(bool? isActive) => database.Query(
        """
        SELECT ProgrammeId, Semester, COUNT(*)
        FROM Student
        WHERE @isActive IS NULL OR IsActive = @isActive
        GROUP BY ProgrammeId, Semester
        ORDER BY ProgrammeId, Semester
        """,
        reader => new ClassCount(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)),
        ("@isActive", ToFlag(isActive)));

    public Student? Get(int id) => database.Query(
        $"""
        SELECT {Columns}, s.Photo
        FROM Student s JOIN Programme p ON p.Id = s.ProgrammeId
        WHERE s.Id = @id
        """,
        reader =>
        {
            var student = ReadStudent(reader);
            student.Photo = reader.IsDBNull(10) ? null : reader.GetFieldValue<byte[]>(10);
            return student;
        },
        ("@id", id)).FirstOrDefault();

    public bool NumberExists(string studentNumber, int exceptId) => database.Count(
        "SELECT COUNT(*) FROM Student WHERE StudentNumber = @number AND Id <> @exceptId",
        ("@number", studentNumber), ("@exceptId", exceptId)) > 0;

    public void Save(Student student)
    {
        var sql = student.Id == 0
            ? """
              INSERT INTO Student (StudentNumber, FullName, Email, Phone, DateOfBirth,
                                   ProgrammeId, Semester, Photo, IsActive)
              VALUES (@number, @name, @email, @phone, @dateOfBirth,
                      @programmeId, @semester, @photo, @isActive)
              """
            : """
              UPDATE Student
              SET StudentNumber = @number, FullName = @name, Email = @email, Phone = @phone,
                  DateOfBirth = @dateOfBirth, ProgrammeId = @programmeId, Semester = @semester,
                  Photo = @photo, IsActive = @isActive
              WHERE Id = @id
              """;

        database.Execute(sql,
            ("@number", student.StudentNumber),
            ("@name", student.FullName),
            ("@email", student.Email),
            ("@phone", student.Phone),
            ("@dateOfBirth", student.DateOfBirth?.ToString(DateFormat, CultureInfo.InvariantCulture)),
            ("@programmeId", student.ProgrammeId),
            ("@semester", student.Semester),
            ("@photo", student.Photo),
            ("@isActive", student.IsActive ? 1 : 0),
            ("@id", student.Id));
    }

    public void SetActive(int id, bool isActive) => database.Execute(
        "UPDATE Student SET IsActive = @isActive WHERE Id = @id",
        ("@isActive", isActive ? 1 : 0), ("@id", id));

    public void Delete(int id) =>
        database.Execute("DELETE FROM Student WHERE Id = @id", ("@id", id));

    // SQLite has no Boolean type, so true and false are stored as 1 and 0.
    private static int? ToFlag(bool? value) => value is bool flag ? (flag ? 1 : 0) : null;

    private static Student ReadStudent(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        StudentNumber = reader.GetString(1),
        FullName = reader.GetString(2),
        Email = reader.IsDBNull(3) ? null : reader.GetString(3),
        Phone = reader.IsDBNull(4) ? null : reader.GetString(4),
        DateOfBirth = reader.IsDBNull(5)
            ? null
            : DateOnly.ParseExact(reader.GetString(5), DateFormat, CultureInfo.InvariantCulture),
        ProgrammeId = reader.GetInt32(6),
        Semester = reader.GetInt32(7),
        IsActive = reader.GetInt32(8) == 1,
        ProgrammeCode = reader.GetString(9)
    };
}
