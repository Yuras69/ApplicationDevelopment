using GradeManager.Core.Data;

namespace GradeManager.Core.Services;

public enum Theme
{
    System,
    Light,
    Dark
}

/// <summary>Remembers how the user likes the application to look and behave.</summary>
public class PreferenceService(ISettingRepository settings)
{
    public static readonly int[] PageSizes = [10, 20, 50];

    private Theme? _theme;
    private int? _pageSize;

    public event Action? Changed;

    public Theme Theme
    {
        get => _theme ??= Enum.TryParse<Theme>(settings.Get(nameof(Theme)), out var saved)
            ? saved
            : Theme.System;
        set
        {
            _theme = value;
            settings.Set(nameof(Theme), value.ToString());
            Changed?.Invoke();
        }
    }

    public int PageSize
    {
        get => _pageSize ??=
            int.TryParse(settings.Get(nameof(PageSize)), out var saved) && PageSizes.Contains(saved)
                ? saved
                : PageSizes[0];
        set
        {
            _pageSize = value;
            settings.Set(nameof(PageSize), value.ToString());
            Changed?.Invoke();
        }
    }
}
