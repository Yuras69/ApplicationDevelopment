namespace GradeManager.Core.Data;

public class SettingRepository(Database database) : ISettingRepository
{
    public string? Get(string key) => database.Query(
        "SELECT Value FROM AppSetting WHERE Key = @key",
        reader => reader.GetString(0), ("@key", key)).FirstOrDefault();

    public void Set(string key, string value) => database.Execute(
        """
        INSERT INTO AppSetting (Key, Value) VALUES (@key, @value)
        ON CONFLICT (Key) DO UPDATE SET Value = excluded.Value
        """,
        ("@key", key), ("@value", value));
}
