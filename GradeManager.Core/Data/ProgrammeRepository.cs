using GradeManager.Core.Models;

namespace GradeManager.Core.Data;

public class ProgrammeRepository(Database database) : IProgrammeRepository
{
    public List<Programme> GetAll() => database.Query(
        "SELECT Id, Code, Name FROM Programme ORDER BY Code",
        reader => new Programme
        {
            Id = reader.GetInt32(0),
            Code = reader.GetString(1),
            Name = reader.GetString(2)
        });

    public bool CodeExists(string code, int exceptId) => database.Count(
        "SELECT COUNT(*) FROM Programme WHERE Code = @code AND Id <> @exceptId",
        ("@code", code), ("@exceptId", exceptId)) > 0;

    public bool IsInUse(int id) => database.Count(
        """
        SELECT (SELECT COUNT(*) FROM Student WHERE ProgrammeId = @id)
             + (SELECT COUNT(*) FROM Subject WHERE ProgrammeId = @id)
        """,
        ("@id", id)) > 0;

    public void Save(Programme programme)
    {
        var sql = programme.Id == 0
            ? "INSERT INTO Programme (Code, Name) VALUES (@code, @name)"
            : "UPDATE Programme SET Code = @code, Name = @name WHERE Id = @id";

        database.Execute(sql,
            ("@code", programme.Code), ("@name", programme.Name), ("@id", programme.Id));
    }

    public void Delete(int id) =>
        database.Execute("DELETE FROM Programme WHERE Id = @id", ("@id", id));
}
