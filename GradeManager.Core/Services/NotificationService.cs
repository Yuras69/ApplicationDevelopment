namespace GradeManager.Core.Services;

/// <summary>Carries a short confirmation message to the layout, which displays it.</summary>
public class NotificationService
{
    public event Action<string>? Shown;

    public void Show(string message) => Shown?.Invoke(message);
}
