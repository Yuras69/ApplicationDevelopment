using System.Globalization;
using GradeManager.Core.Models;

namespace GradeManager.Core.Data;

public class UserRepository(Database database) : IUserRepository
{
    // The application has one teacher account, created the first time it runs.
    public User? Get() => database.Query(
        "SELECT Id, Username, PasswordHash, RecoveryHash, FailedAttempts, LockedUntil FROM User LIMIT 1",
        reader => new User
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            RecoveryHash = reader.GetString(3),
            FailedAttempts = reader.GetInt32(4),
            LockedUntil = reader.IsDBNull(5)
                ? null
                : DateTimeOffset.Parse(reader.GetString(5), CultureInfo.InvariantCulture)
        }).FirstOrDefault();

    public void Insert(User user) => database.Execute(
        """
        INSERT INTO User (Username, PasswordHash, RecoveryHash)
        VALUES (@username, @passwordHash, @recoveryHash)
        """,
        ("@username", user.Username),
        ("@passwordHash", user.PasswordHash),
        ("@recoveryHash", user.RecoveryHash));

    public void Update(User user) => database.Execute(
        """
        UPDATE User
        SET PasswordHash = @passwordHash, RecoveryHash = @recoveryHash,
            FailedAttempts = @failedAttempts, LockedUntil = @lockedUntil
        WHERE Id = @id
        """,
        ("@passwordHash", user.PasswordHash),
        ("@recoveryHash", user.RecoveryHash),
        ("@failedAttempts", user.FailedAttempts),
        ("@lockedUntil", user.LockedUntil?.ToString("O", CultureInfo.InvariantCulture)),
        ("@id", user.Id));
}
