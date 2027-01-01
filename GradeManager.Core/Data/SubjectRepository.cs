using GradeManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace GradeManager.Core.Data;

public class SubjectRepository(Database database) : ISubjectRepository
{
    private const string Columns =
        "s.Id, s.Code, s.Name, s.CreditHours, s.ProgrammeId, s.Semester, p.Code";

    private const string MatchingSubjects =
        """
        FROM Subject s
        JOIN Programme p ON p.Id = s.ProgrammeId
        WHERE (s.Code LIKE @search ESCAPE '\' OR s.Name LIKE @search ESCAPE '\')
          AND (@programmeId IS NULL OR s.ProgrammeId = @programmeId)
          AND (@semester IS NULL OR s.Semester = @semester)
        """;

    public PagedResult<Subject> Search(SubjectFilter filter, int page, int pageSize)
    {
        (string, object?)[] parameters =
        [
            ("@search", LikePattern.Contains(filter.Search)),
            ("@programmeId", filter.ProgrammeId),
            ("@semester", filter.Semester)
        ];
        (string, object?)[] pageParameters =
            [.. parameters, ("@limit", pageSize), ("@offset", (page - 1) * pageSize)];

        const string pageOfSubjects =
            $"{MatchingSubjects} ORDER BY s.Semester, s.Code LIMIT @limit OFFSET @offset";

        var total = database.Count($"SELECT COUNT(*) {MatchingSubjects}", parameters);
        var subjects = database.Query(
            $"SELECT {Columns} {pageOfSubjects}", ReadSubject, pageParameters);

        // One query fetches the components for the whole page, instead of one per subject.
        var components = database.Query(
            $"""
            SELECT Id, Name, MaximumMarks, Weighting, SubjectId
            FROM AssessmentComponent
            WHERE SubjectId IN (SELECT s.Id {pageOfSubjects})
            ORDER BY Id
            """,
            reader => (SubjectId: reader.GetInt32(4), Component: ReadComponent(reader)),
            pageParameters)
            .ToLookup(row => row.SubjectId, row => row.Component);

        foreach (var subject in subjects)
        {
            subject.Components = [.. components[subject.Id]];
        }

        return new PagedResult<Subject>(subjects, total, page, pageSize);
    }

    public List<ClassCount> CountByClass() => database.Query(
        """
        SELECT ProgrammeId, Semester, COUNT(*)
        FROM Subject
        GROUP BY ProgrammeId, Semester
        ORDER BY ProgrammeId, Semester
        """,
        reader => new ClassCount(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));

    public Subject? Get(int id)
    {
        var subject = database.Query(
            $"SELECT {Columns} FROM Subject s JOIN Programme p ON p.Id = s.ProgrammeId WHERE s.Id = @id",
            ReadSubject, ("@id", id)).FirstOrDefault();

        if (subject is not null)
        {
            subject.Components = database.Query(
                """
                SELECT Id, Name, MaximumMarks, Weighting
                FROM AssessmentComponent WHERE SubjectId = @id ORDER BY Id
                """,
                ReadComponent, ("@id", id));
        }
        return subject;
    }

    public bool CodeExists(string code, int exceptId) => database.Count(
        "SELECT COUNT(*) FROM Subject WHERE Code = @code AND Id <> @exceptId",
        ("@code", code), ("@exceptId", exceptId)) > 0;

    /// <summary>Saves the subject and its components together, in one transaction.</summary>
    public void Save(Subject subject) => database.InTransaction(connection =>
    {
        var subjectId = subject.Id == 0
            ? InsertSubject(connection, subject)
            : UpdateSubject(connection, subject);

        RemoveDeletedComponents(connection, subject, subjectId);

        // Names must be unique within a subject. Clearing the old ones first lets the
        // user swap two names without the first update colliding with the second row.
        Database.Execute(connection,
            "UPDATE AssessmentComponent SET Name = '#' || Id WHERE SubjectId = @subjectId",
            ("@subjectId", subjectId));

        foreach (var component in subject.Components)
        {
            SaveComponent(connection, component, subjectId);
        }
    });

    public void Delete(int id) =>
        database.Execute("DELETE FROM Subject WHERE Id = @id", ("@id", id));

    private static int InsertSubject(SqliteConnection connection, Subject subject)
    {
        Database.Execute(connection,
            """
            INSERT INTO Subject (Code, Name, CreditHours, ProgrammeId, Semester)
            VALUES (@code, @name, @creditHours, @programmeId, @semester)
            """,
            SubjectParameters(subject));
        return Convert.ToInt32(Database.Scalar(connection, "SELECT last_insert_rowid()"));
    }

    private static int UpdateSubject(SqliteConnection connection, Subject subject)
    {
        Database.Execute(connection,
            """
            UPDATE Subject
            SET Code = @code, Name = @name, CreditHours = @creditHours,
                ProgrammeId = @programmeId, Semester = @semester
            WHERE Id = @id
            """,
            [.. SubjectParameters(subject), ("@id", subject.Id)]);
        return subject.Id;
    }

    private static (string, object?)[] SubjectParameters(Subject subject) =>
    [
        ("@code", subject.Code),
        ("@name", subject.Name),
        ("@creditHours", subject.CreditHours),
        ("@programmeId", subject.ProgrammeId),
        ("@semester", subject.Semester)
    ];

    private static void RemoveDeletedComponents(
        SqliteConnection connection, Subject subject, int subjectId)
    {
        // These IDs are integers from our own objects, so joining them into the SQL is safe.
        var keptIds = string.Join(",", subject.Components.Select(component => component.Id));
        Database.Execute(connection,
            $"DELETE FROM AssessmentComponent WHERE SubjectId = @subjectId AND Id NOT IN ({keptIds})",
            ("@subjectId", subjectId));
    }

    // Existing components keep their ID, because recorded marks will refer to it.
    private static void SaveComponent(
        SqliteConnection connection, AssessmentComponent component, int subjectId)
    {
        var sql = component.Id == 0
            ? """
              INSERT INTO AssessmentComponent (SubjectId, Name, MaximumMarks, Weighting)
              VALUES (@subjectId, @name, @maximumMarks, @weighting)
              """
            : """
              UPDATE AssessmentComponent
              SET Name = @name, MaximumMarks = @maximumMarks, Weighting = @weighting
              WHERE Id = @id AND SubjectId = @subjectId
              """;

        Database.Execute(connection, sql,
            ("@subjectId", subjectId),
            ("@name", component.Name),
            ("@maximumMarks", component.MaximumMarks),
            ("@weighting", component.Weighting),
            ("@id", component.Id));
    }

    private static Subject ReadSubject(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        Name = reader.GetString(2),
        CreditHours = reader.GetInt32(3),
        ProgrammeId = reader.GetInt32(4),
        Semester = reader.GetInt32(5),
        ProgrammeCode = reader.GetString(6)
    };

    private static AssessmentComponent ReadComponent(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        MaximumMarks = reader.GetInt32(2),
        Weighting = reader.GetInt32(3)
    };
}
