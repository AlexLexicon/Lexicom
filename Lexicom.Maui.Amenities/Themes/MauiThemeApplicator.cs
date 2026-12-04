using Lexicom.Maui.Amenities.Exceptions;
using Lexicom.Maui.Amenities.Extensions;

namespace Lexicom.Maui.Amenities.Themes;

public class MauiThemeApplicator : IThemeApplicator
{
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="ThemeDoesNotExistException"/>
    /// <exception cref="ApplicationNullException"/>
    public Task ApplyAsync(string theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        Application application = GetApplication();

        IReadOnlyList<ThemeResourceDictionary> themeResourceDictionaries = application.GetThemeResourceDictionaries();

        ThemeResourceDictionary? themeResourceDictionary = themeResourceDictionaries.FirstOrDefault(trd => string.Equals(trd.Theme, theme, StringComparison.OrdinalIgnoreCase));

        if (themeResourceDictionary is null)
        {
            throw new ThemeDoesNotExistException(theme);
        }

        //by removing and then adding the dictionary we are moving it
        //to the end of the list which is the one that will be used.
        application.Resources.MergedDictionaries.Remove(themeResourceDictionary);
        application.Resources.MergedDictionaries.Add(themeResourceDictionary);

        application.UserAppTheme = themeResourceDictionary.SystemTheme switch
        {
            SystemTheme.Unspecified => AppTheme.Unspecified,
            SystemTheme.Light => AppTheme.Light,
            SystemTheme.Dark => AppTheme.Dark,
            _ => throw new NotImplementedException($"The '{nameof(AppTheme)}' for the '{nameof(SystemTheme)}' value '{themeResourceDictionary.SystemTheme}' is not implemented."),
        };

        return Task.CompletedTask;
    }

    /// <exception cref="ApplicationNullException"/>
    protected virtual Application GetApplication()
    {
        return Application.Current ?? throw new ApplicationNullException();
    }
}
