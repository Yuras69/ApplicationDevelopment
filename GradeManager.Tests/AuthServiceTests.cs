using GradeManager.Core.Data;
using GradeManager.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace GradeManager.Tests;

public class AuthServiceTests
{
    private const string Password = "correct horse";
    private readonly Database _database = new TestDatabase().Database;
    private readonly ManualClock _clock = new();

    private AuthService CreateService() =>
        new(new UserRepository(_database), _clock, NullLogger<AuthService>.Instance);

    [Fact]
    public void NewDatabaseNeedsSetup() =>
        Assert.Equal(AuthState.NeedsSetup, CreateService().State);

    [Fact]
    public void PasswordIsNeverStoredAsPlainText()
    {
        CreateService().CreateAccount("teacher", Password);
        var user = new UserRepository(_database).Get()!;
        Assert.DoesNotContain(Password, user.PasswordHash);
    }

    [Fact]
    public void CorrectPasswordSignsIn()
    {
        var auth = CreateService();
        auth.CreateAccount("teacher", Password);
        auth.SignIn("TEACHER", Password);
        Assert.Equal(AuthState.SignedIn, auth.State);
    }

    [Fact]
    public void WeakPasswordsAreRejected()
    {
        var auth = CreateService();
        Assert.Throws<AppException>(() => auth.CreateAccount("teacher", "short"));
        Assert.Throws<AppException>(() => auth.CreateAccount("teacher", "12345"));
    }

    [Fact]
    public void RepeatedFailuresPauseAccessEvenAfterARestart()
    {
        var auth = CreateService();
        auth.CreateAccount("teacher", Password);
        for (var attempt = 0; attempt < AuthService.MaximumAttempts; attempt++)
        {
            Assert.Throws<AppException>(() => auth.SignIn("teacher", "wrong password"));
        }

        var restarted = CreateService();
        Assert.Throws<AppException>(() => restarted.SignIn("teacher", Password));

        _clock.Now += AuthService.LockoutPeriod;
        restarted.SignIn("teacher", Password);
        Assert.Equal(AuthState.SignedIn, restarted.State);
    }

    [Fact]
    public void LockedApplicationOpensWithThePassword()
    {
        var auth = CreateService();
        auth.CreateAccount("teacher", Password);
        auth.Lock();
        Assert.Throws<AppException>(() => auth.Unlock("wrong password"));
        auth.Unlock(Password);
        Assert.Equal(AuthState.SignedIn, auth.State);
    }

    [Fact]
    public void ChangingPasswordReplacesTheOldOne()
    {
        var auth = CreateService();
        auth.CreateAccount("teacher", Password);
        auth.ChangePassword(Password, "481516");
        Assert.Throws<AppException>(() => auth.SignIn("teacher", Password));
        auth.SignIn("teacher", "481516");
    }

    [Fact]
    public void RecoveryCodeWorksOnce()
    {
        var auth = CreateService();
        var code = auth.CreateAccount("teacher", Password);
        var replacement = auth.ResetPassword(code.ToLowerInvariant(), "new password");

        auth.SignIn("teacher", "new password");
        Assert.NotEqual(code, replacement);
        Assert.Throws<AppException>(() => auth.ResetPassword(code, "another password"));
    }

    private class ManualClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2027, 1, 1, 9, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
