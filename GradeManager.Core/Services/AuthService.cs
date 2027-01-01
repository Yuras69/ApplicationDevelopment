using System.Security.Cryptography;
using GradeManager.Core.Data;
using GradeManager.Core.Models;
using Microsoft.Extensions.Logging;

namespace GradeManager.Core.Services;

public enum AuthState
{
    NeedsSetup,
    SignedOut,
    Locked,
    SignedIn
}

/// <summary>Creates the teacher's account and controls access to the application.</summary>
public class AuthService(
    IUserRepository users, TimeProvider clock, ILogger<AuthService> logger)
{
    public const int MaximumAttempts = 5;
    public static readonly TimeSpan LockoutPeriod = TimeSpan.FromMinutes(1);

    private const int MinimumPasswordLength = 8;
    private const int MinimumPinLength = 6;

    // Leaves out 0, 1, I and O, which are easy to confuse when written down.
    private const string RecoveryAlphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const int RecoveryCodeLength = 16;

    private AuthState? _state;

    public event Action? StateChanged;

    public AuthState State =>
        _state ??= users.Get() is null ? AuthState.NeedsSetup : AuthState.SignedOut;

    public string Username => users.Get()?.Username ?? "";

    /// <summary>
    /// Creates the account and returns the recovery code. The code is not stored in a
    /// readable form, so the user must write it down. Call SignIn once they have.
    /// </summary>
    public string CreateAccount(string username, string password)
    {
        if (users.Get() is not null)
        {
            throw new AppException("An account already exists on this computer.");
        }
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new AppException("Enter a username.");
        }
        CheckStrength(password);

        var recoveryCode = NewRecoveryCode();
        users.Insert(new User
        {
            Username = username.Trim(),
            PasswordHash = PasswordHasher.Hash(password),
            RecoveryHash = PasswordHasher.Hash(recoveryCode)
        });
        logger.LogInformation("Account created.");
        return FormatRecoveryCode(recoveryCode);
    }

    public void SignIn(string username, string password)
    {
        var user = RequireUser();
        Attempt(user, "The username or password is incorrect.", () =>
            string.Equals(user.Username, username.Trim(), StringComparison.OrdinalIgnoreCase)
            && PasswordHasher.Verify(password, user.PasswordHash));
        ChangeState(AuthState.SignedIn);
    }

    /// <summary>Opens a locked application again. The username is already known.</summary>
    public void Unlock(string password)
    {
        CheckPassword(RequireUser(), password);
        ChangeState(AuthState.SignedIn);
    }

    public void Lock() => ChangeState(AuthState.Locked);

    public void SignOut() => ChangeState(AuthState.SignedOut);

    public void ChangePassword(string currentPassword, string newPassword)
    {
        var user = RequireUser();
        CheckPassword(user, currentPassword);
        CheckStrength(newPassword);

        user.PasswordHash = PasswordHasher.Hash(newPassword);
        users.Update(user);
        logger.LogInformation("Password changed.");
    }

    /// <summary>
    /// Sets a new password using the recovery code. Each code works once, so this
    /// returns a replacement.
    /// </summary>
    public string ResetPassword(string recoveryCode, string newPassword)
    {
        var user = RequireUser();
        CheckStrength(newPassword);
        var typedCode = new string(recoveryCode.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        Attempt(user, "That recovery code is incorrect.",
            () => PasswordHasher.Verify(typedCode, user.RecoveryHash));

        user.PasswordHash = PasswordHasher.Hash(newPassword);
        logger.LogInformation("Password reset with the recovery code.");
        return ReplaceRecoveryCode(user);
    }

    /// <summary>Issues a new recovery code for a user who has lost the old one.</summary>
    public string RenewRecoveryCode(string password)
    {
        var user = RequireUser();
        CheckPassword(user, password);
        return ReplaceRecoveryCode(user);
    }

    private void CheckPassword(User user, string password) =>
        Attempt(user, "That password is incorrect.",
            () => PasswordHasher.Verify(password, user.PasswordHash));

    // Failed attempts are saved, so closing the application does not reset the count.
    private void Attempt(User user, string failureMessage, Func<bool> isCorrect)
    {
        var now = clock.GetUtcNow();
        if (user.LockedUntil > now)
        {
            var seconds = (int)Math.Ceiling((user.LockedUntil.Value - now).TotalSeconds);
            throw new AppException($"Too many incorrect attempts. Try again in {seconds} seconds.");
        }

        if (isCorrect())
        {
            user.FailedAttempts = 0;
            user.LockedUntil = null;
            users.Update(user);
            return;
        }

        user.FailedAttempts++;
        if (user.FailedAttempts >= MaximumAttempts)
        {
            user.FailedAttempts = 0;
            user.LockedUntil = now + LockoutPeriod;
            logger.LogWarning("Access paused after {Count} incorrect attempts.", MaximumAttempts);
        }
        users.Update(user);
        throw new AppException(failureMessage);
    }

    private static void CheckStrength(string password)
    {
        var isPin = password.Length > 0 && password.All(char.IsAsciiDigit);
        if (password.Length < (isPin ? MinimumPinLength : MinimumPasswordLength))
        {
            throw new AppException(
                $"Use a password of at least {MinimumPasswordLength} characters, " +
                $"or a PIN of at least {MinimumPinLength} digits.");
        }
    }

    private string ReplaceRecoveryCode(User user)
    {
        var code = NewRecoveryCode();
        user.RecoveryHash = PasswordHasher.Hash(code);
        users.Update(user);
        return FormatRecoveryCode(code);
    }

    private static string NewRecoveryCode() =>
        RandomNumberGenerator.GetString(RecoveryAlphabet, RecoveryCodeLength);

    private static string FormatRecoveryCode(string code) =>
        string.Join("-", code.Chunk(4).Select(group => new string(group)));

    private User RequireUser() =>
        users.Get() ?? throw new AppException("Create an account first.");

    private void ChangeState(AuthState state)
    {
        _state = state;
        StateChanged?.Invoke();
    }
}
