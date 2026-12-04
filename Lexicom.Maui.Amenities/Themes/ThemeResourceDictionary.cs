namespace Lexicom.Maui.Amenities.Themes;

public class ThemeResourceDictionary : ResourceDictionary
{
    public string? Theme { get; set; }

    /// <summary>
    /// The light or dark mode that the platform drawn parts of the application (such as alerts, pickers,
    /// the keyboard and the status bar) and any 'AppThemeBinding' should use while this theme is applied.
    /// <see cref="SystemTheme.Unspecified"/> means they follow the operating system.
    /// </summary>
    public SystemTheme SystemTheme { get; set; } = SystemTheme.Unspecified;
}
