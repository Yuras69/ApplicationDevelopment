using GradeManager.Core.Models;

namespace GradeManager.Core.Services;

/// <summary>Adds invented records, so the application can be tried out straight away.</summary>
public class SampleDataService(
    ProgrammeService programmes, StudentService students, SubjectService subjects)
{
    private const int StudentCount = 45;

    private static readonly string[] FirstNames =
    [
        "Aarav", "Anisha", "Bibek", "Deepa", "Gaurav", "Isha", "Kiran", "Manish",
        "Nisha", "Prakash", "Ritu", "Sagar", "Sunita", "Tenzin", "Yuna"
    ];

    private static readonly string[] LastNames =
        ["Adhikari", "Gurung", "Karki", "Maharjan", "Rai", "Shrestha", "Tamang", "Thapa"];

    public bool CanLoad => programmes.GetAll().Count == 0;

    public void Load()
    {
        if (!CanLoad)
        {
            throw new AppException("Sample data can only be added to an empty database.");
        }

        programmes.Save(new Programme { Code = "BSC-CS", Name = "BSc (Hons) Computing" });
        programmes.Save(new Programme { Code = "BBA", Name = "Bachelor of Business Administration" });
        var all = programmes.GetAll();
        var business = all.Single(programme => programme.Code == "BBA").Id;
        var computing = all.Single(programme => programme.Code == "BSC-CS").Id;

        AddSubject("CS101", "Programming Fundamentals", computing, 1, ("Coursework", 40), ("Practical Exam", 20), ("Unseen Exam", 40));
        AddSubject("CS102", "Computer Systems", computing, 1, ("Coursework", 50), ("Unseen Exam", 50));
        AddSubject("CS201", "Databases", computing, 2, ("Coursework", 30), ("Group Coursework", 30), ("Unseen Exam", 40));
        AddSubject("CS301", "Application Development", computing, 3, ("Coursework", 60), ("Practical Exam", 40));
        AddSubject("BA101", "Principles of Management", business, 1, ("Coursework", 40), ("Unseen Exam", 60));
        AddSubject("BA201", "Financial Accounting", business, 2, ("Group Coursework", 25), ("Coursework", 25), ("Unseen Exam", 50));

        for (var index = 0; index < StudentCount; index++)
        {
            var firstName = FirstNames[index % FirstNames.Length];
            var lastName = LastNames[index % LastNames.Length];
            students.Save(new Student
            {
                StudentNumber = $"S{2026001 + index}",
                FullName = $"{firstName} {lastName}",
                Email = $"{firstName}.{lastName}{index + 1}@example.com".ToLowerInvariant(),
                ProgrammeId = index % 3 == 0 ? business : computing,
                Semester = index / 12 + 1,
                IsActive = index % 15 != 14
            });
        }
    }

    private void AddSubject(
        string code, string name, int programmeId, int semester,
        params (string Name, int Weighting)[] components) =>
        subjects.Save(new Subject
        {
            Code = code,
            Name = name,
            ProgrammeId = programmeId,
            Semester = semester,
            Components = [.. components.Select(component => new AssessmentComponent
            {
                Name = component.Name,
                Weighting = component.Weighting
            })]
        });
}
