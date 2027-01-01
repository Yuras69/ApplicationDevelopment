using GradeManager.Core.Models;

namespace GradeManager.Core.Data;

// Services depend on these interfaces rather than on SQLite, so storage can be
// replaced (for example, with an in-memory version) without changing the rules.

public interface IUserRepository
{
    User? Get();
    void Insert(User user);
    void Update(User user);
}

public interface ISettingRepository
{
    string? Get(string key);
    void Set(string key, string value);
}

public interface IProgrammeRepository
{
    List<Programme> GetAll();
    bool CodeExists(string code, int exceptId);
    bool IsInUse(int id);
    void Save(Programme programme);
    void Delete(int id);
}

public interface IStudentRepository
{
    PagedResult<Student> Search(StudentFilter filter, int page, int pageSize);
    List<ClassCount> CountByClass(bool? isActive);
    Student? Get(int id);
    bool NumberExists(string studentNumber, int exceptId);
    void Save(Student student);
    void SetActive(int id, bool isActive);
    void Delete(int id);
}

public interface ISubjectRepository
{
    PagedResult<Subject> Search(SubjectFilter filter, int page, int pageSize);
    List<ClassCount> CountByClass();
    Subject? Get(int id);
    bool CodeExists(string code, int exceptId);
    void Save(Subject subject);
    void Delete(int id);
}
