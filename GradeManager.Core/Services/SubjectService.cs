using GradeManager.Core.Data;
using GradeManager.Core.Models;

namespace GradeManager.Core.Services;

public class SubjectService(ISubjectRepository subjects)
{
    public PagedResult<Subject> Search(SubjectFilter filter, int page, int pageSize) =>
        subjects.Search(filter, page, pageSize);

    public List<ClassCount> CountByClass() => subjects.CountByClass();

    public Subject Get(int id) =>
        subjects.Get(id) ?? throw new AppException("That subject no longer exists.");

    public void Save(Subject subject)
    {
        subject.Code = subject.Code.Trim().ToUpperInvariant();
        subject.Name = subject.Name.Trim();
        ModelValidator.Check(subject);
        CheckComponents(subject);

        if (subjects.CodeExists(subject.Code, subject.Id))
        {
            throw new AppException($"A subject with the code {subject.Code} already exists.");
        }
        subjects.Save(subject);
    }

    public void Delete(int id) => subjects.Delete(id);

    private static void CheckComponents(Subject subject)
    {
        if (subject.Components.Count == 0)
        {
            throw new AppException("Add at least one assessment component.");
        }

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var component in subject.Components)
        {
            component.Name = component.Name.Trim();
            ModelValidator.Check(component);
            if (!names.Add(component.Name))
            {
                throw new AppException($"There is more than one component called {component.Name}.");
            }
        }

        if (subject.TotalWeighting != AcademicRules.RequiredWeighting)
        {
            throw new AppException(
                $"Weightings must add up to 100%. They currently add up to {subject.TotalWeighting}%.");
        }
    }
}
