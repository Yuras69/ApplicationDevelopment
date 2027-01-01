using GradeManager.Core.Data;
using GradeManager.Core.Models;
using GradeManager.Core.Services;

namespace GradeManager.Tests;

/// <summary>Gives each test its own new database file containing one programme.</summary>
public class TestDatabase
{
    public Database Database { get; }
    public ProgrammeService Programmes { get; }
    public StudentService Students { get; }
    public SubjectService Subjects { get; }
    public int ProgrammeId { get; }

    public TestDatabase()
    {
        Database = new Database(Path.Combine(Path.GetTempPath(), $"grades-test-{Guid.NewGuid()}.db"));
        Database.Initialise();

        Programmes = new ProgrammeService(new ProgrammeRepository(Database));
        Students = new StudentService(new StudentRepository(Database));
        Subjects = new SubjectService(new SubjectRepository(Database));

        Programmes.Save(new Programme { Code = "BSC", Name = "Computing" });
        ProgrammeId = Programmes.GetAll().Single().Id;
    }

    public Student NewStudent(string number = "S1", string name = "Asha Rai") =>
        new() { StudentNumber = number, FullName = name, ProgrammeId = ProgrammeId };

    public Subject NewSubject(params (string Name, int Weighting)[] components) => new()
    {
        Code = "CS101",
        Name = "Programming",
        ProgrammeId = ProgrammeId,
        Components = [.. components.Select(component => new AssessmentComponent
        {
            Name = component.Name,
            Weighting = component.Weighting
        })]
    };
}
