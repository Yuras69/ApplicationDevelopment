using GradeManager.Core.Data;
using GradeManager.Core.Models;

namespace GradeManager.Core.Services;

public class ProgrammeService(IProgrammeRepository programmes)
{
    public List<Programme> GetAll() => programmes.GetAll();

    public void Save(Programme programme)
    {
        programme.Code = programme.Code.Trim().ToUpperInvariant();
        programme.Name = programme.Name.Trim();
        ModelValidator.Check(programme);

        if (programmes.CodeExists(programme.Code, programme.Id))
        {
            throw new AppException($"A programme with the code {programme.Code} already exists.");
        }
        programmes.Save(programme);
    }

    public void Delete(int id)
    {
        if (programmes.IsInUse(id))
        {
            throw new AppException(
                "This programme still has students or subjects. Move or delete them first.");
        }
        programmes.Delete(id);
    }
}
