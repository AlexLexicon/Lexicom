namespace Lexicom.Maui.Amenities.Themes;

/*
 * the system theme is the light or dark mode of the operating system.
 */
public interface ISystemThemeAccessor
{
    /// <summary>
    /// Gets the light or dark theme of the operating system or <see cref="SystemTheme.Unspecified"/> when the operating system does not have one.
    /// </summary>
    SystemTheme GetSystemTheme();
}
