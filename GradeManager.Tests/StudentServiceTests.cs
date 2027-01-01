using GradeManager.Core.Models;
using GradeManager.Core.Services;

namespace GradeManager.Tests;

public class StudentServiceTests
{
    private readonly TestDatabase _db = new();

    private Student Only(StudentFilter filter) =>
        Assert.Single(_db.Students.Search(filter, 1, 10).Items);

    [Fact]
    public void SavedStudentKeepsEveryDetail()
    {
        var student = _db.NewStudent();
        student.Email = "asha@example.com";
        student.Phone = "+977 9800000000";
        student.DateOfBirth = new DateOnly(2005, 4, 13);
        student.Photo = [0xFF, 0xD8, 0xFF, 1, 2, 3];
        _db.Students.Save(student);

        var saved = _db.Students.Get(Only(new StudentFilter()).Id);
        Assert.Equal("asha@example.com", saved.Email);
        Assert.Equal("+977 9800000000", saved.Phone);
        Assert.Equal(new DateOnly(2005, 4, 13), saved.DateOfBirth);
        Assert.Equal(student.Photo, saved.Photo);
        Assert.Equal("BSC", saved.ProgrammeCode);
    }

    [Fact]
    public void DuplicateStudentIdIsRejected()
    {
        _db.Students.Save(_db.NewStudent("S1"));
        Assert.Throws<AppException>(() => _db.Students.Save(_db.NewStudent("s1", "Someone Else")));
    }

    [Fact]
    public void StudentCanBeUpdatedWithoutChangingTheirId()
    {
        _db.Students.Save(_db.NewStudent());
        var student = _db.Students.Get(Only(new StudentFilter()).Id);
        student.FullName = "Asha Gurung";
        _db.Students.Save(student);
        Assert.Equal("Asha Gurung", Only(new StudentFilter()).FullName);
    }

    [Fact]
    public void InvalidDetailsAreRejected()
    {
        var badEmail = _db.NewStudent();
        badEmail.Email = "not-an-email";
        Assert.Throws<AppException>(() => _db.Students.Save(badEmail));

        var notBornYet = _db.NewStudent();
        notBornYet.DateOfBirth = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        Assert.Throws<AppException>(() => _db.Students.Save(notBornYet));

        Assert.Throws<AppException>(() => _db.Students.Save(_db.NewStudent(name: " ")));
    }

    [Fact]
    public void RenamedFileIsNotAcceptedAsAPhoto()
    {
        var student = _db.NewStudent();
        student.Photo = "MZ program"u8.ToArray();
        Assert.Throws<AppException>(() => _db.Students.Save(student));
    }

    [Fact]
    public void DeactivatedStudentIsHiddenButKept()
    {
        _db.Students.Save(_db.NewStudent());
        var id = Only(new StudentFilter()).Id;
        _db.Students.SetActive(id, false);
        Assert.Empty(_db.Students.Search(new StudentFilter(IsActive: true), 1, 10).Items);
        Assert.Equal(id, Only(new StudentFilter(IsActive: false)).Id);
    }

    [Fact]
    public void DeletedStudentIsGone()
    {
        _db.Students.Save(_db.NewStudent());
        var id = Only(new StudentFilter()).Id;
        _db.Students.Delete(id);
        Assert.Throws<AppException>(() => _db.Students.Get(id));
    }

    [Fact]
    public void SearchMatchesNameIdAndProgramme()
    {
        _db.Students.Save(_db.NewStudent("S1", "Asha Rai"));
        _db.Students.Save(_db.NewStudent("S2", "Bibek Karki"));
        Assert.Equal("S2", Only(new StudentFilter("karki")).StudentNumber);
        Assert.Equal("Asha Rai", Only(new StudentFilter("s1")).FullName);
        Assert.Equal(2, _db.Students.Search(new StudentFilter("computing"), 1, 10).TotalCount);
        Assert.Empty(_db.Students.Search(new StudentFilter("%"), 1, 10).Items);
    }

    [Fact]
    public void PagesCoverEveryStudentOnce()
    {
        for (var number = 1; number <= 25; number++)
        {
            _db.Students.Save(_db.NewStudent($"S{number}", $"Student {number}"));
        }

        var pages = Enumerable.Range(1, 3)
            .Select(page => _db.Students.Search(new StudentFilter(), page, 10)).ToList();
        Assert.Equal(3, pages[0].PageCount);
        Assert.Equal(5, pages[2].Items.Count);
        Assert.Equal(25, pages.SelectMany(page => page.Items).Select(s => s.Id).Distinct().Count());
    }

    [Fact]
    public void ProgrammeWithStudentsCannotBeDeleted()
    {
        _db.Students.Save(_db.NewStudent());
        Assert.Throws<AppException>(() => _db.Programmes.Delete(_db.ProgrammeId));
    }

    [Fact]
    public void ClassCountsFollowTheStatusFilter()
    {
        _db.Students.Save(_db.NewStudent("S1"));
        _db.Students.Save(_db.NewStudent("S2"));
        var second = _db.Students.Search(new StudentFilter("S2"), 1, 1).Items.Single();
        _db.Students.SetActive(second.Id, false);

        Assert.Equal(new ClassCount(_db.ProgrammeId, 1, 1), _db.Students.CountByClass(true).Single());
        Assert.Equal(new ClassCount(_db.ProgrammeId, 1, 2), _db.Students.CountByClass(null).Single());
    }
}
