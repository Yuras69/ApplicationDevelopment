using GradeManager.Core.Models;
using GradeManager.Core.Services;

namespace GradeManager.Tests;

public class SubjectServiceTests
{
    private readonly TestDatabase _db = new();

    private Subject SaveAndReload(Subject subject)
    {
        _db.Subjects.Save(subject);
        return _db.Subjects.Get(_db.Subjects.Search(new SubjectFilter(), 1, 10).Items.Single().Id);
    }

    [Fact]
    public void SubjectIsSavedWithItsComponents()
    {
        var saved = SaveAndReload(_db.NewSubject(("Coursework", 60), ("Unseen Exam", 40)));
        Assert.Equal(["Coursework", "Unseen Exam"], saved.Components.Select(c => c.Name));
        Assert.Equal(100, saved.TotalWeighting);
    }

    [Fact]
    public void WeightingsMustAddUpToOneHundred()
    {
        Assert.Throws<AppException>(() => _db.Subjects.Save(_db.NewSubject(("Coursework", 90))));
        Assert.Throws<AppException>(() =>
            _db.Subjects.Save(_db.NewSubject(("Coursework", 60), ("Unseen Exam", 50))));
    }

    [Fact]
    public void ComponentsAreRequiredAndMustBeDifferent()
    {
        Assert.Throws<AppException>(() => _db.Subjects.Save(_db.NewSubject()));
        Assert.Throws<AppException>(() =>
            _db.Subjects.Save(_db.NewSubject(("Exam", 50), ("exam", 50))));
    }

    [Fact]
    public void EditingKeepsComponentIdsAndAllowsNamesToBeSwapped()
    {
        var subject = SaveAndReload(_db.NewSubject(("Coursework", 60), ("Unseen Exam", 40)));
        var firstId = subject.Components[0].Id;
        (subject.Components[0].Name, subject.Components[1].Name) =
            (subject.Components[1].Name, subject.Components[0].Name);

        var saved = SaveAndReload(subject);
        Assert.Equal("Unseen Exam", saved.Components.Single(c => c.Id == firstId).Name);
    }

    [Fact]
    public void RemovedComponentIsDeleted()
    {
        var subject = SaveAndReload(_db.NewSubject(("Coursework", 60), ("Unseen Exam", 40)));
        subject.Components.RemoveAt(1);
        subject.Components[0].Weighting = 100;
        Assert.Single(SaveAndReload(subject).Components);
    }

    [Fact]
    public void DuplicateSubjectCodeIsRejected()
    {
        _db.Subjects.Save(_db.NewSubject(("Coursework", 100)));
        Assert.Throws<AppException>(() => _db.Subjects.Save(_db.NewSubject(("Coursework", 100))));
    }

    [Fact]
    public void DeletingASubjectDeletesItsComponents()
    {
        var subject = SaveAndReload(_db.NewSubject(("Coursework", 100)));
        _db.Subjects.Delete(subject.Id);
        Assert.Equal(0, _db.Database.Count("SELECT COUNT(*) FROM AssessmentComponent"));
    }

    [Fact]
    public void SearchLoadsTheRightComponentsForEachSubject()
    {
        var first = _db.NewSubject(("Coursework", 100));
        var second = _db.NewSubject(("Unseen Exam", 100));
        second.Code = "CS102";
        _db.Subjects.Save(first);
        _db.Subjects.Save(second);

        var found = _db.Subjects.Search(new SubjectFilter("cs102"), 1, 10).Items;
        Assert.Equal("Unseen Exam", Assert.Single(Assert.Single(found).Components).Name);
    }
}
