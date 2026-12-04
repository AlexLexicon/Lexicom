using Lexicom.Maui.Amenities.Exceptions;

namespace Lexicom.Maui.Amenities.Themes;

public interface IThemeApplicator
{
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="ThemeDoesNotExistException"/>
    Task ApplyAsync(string theme);
}
