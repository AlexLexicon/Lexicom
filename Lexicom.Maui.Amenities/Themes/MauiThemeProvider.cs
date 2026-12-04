using Lexicom.Maui.Amenities.Exceptions;
using Lexicom.Maui.Amenities.Extensions;

namespace Lexicom.Maui.Amenities.Themes;

public class MauiThemeProvider : IThemeProvider
{
    /// <exception cref="ApplicationNullException"/>
    public Task<IReadOnlyList<string>> GetThemesAsync()
    {
        IReadOnlyList<ThemeResourceDictionary> themeResourceDictionaries = GetApplication().GetThemeResourceDictionaries();

        List<string> themes = themeResourceDictionaries
            .Select(trd => trd.Theme)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t!)
            .ToList();

        return Task.FromResult<IReadOnlyList<string>>(themes);
    }

    /// <exception cref="ApplicationNullException"/>
    public async Task<string?> GetAppliedThemeAsync()
    {
        //because in maui resources are applied in the order
        //they occur, we know the currently applied theme
        //is whatever theme is last in the list
        IReadOnlyList<string> themes = await GetThemesAsync();

        return themes.LastOrDefault();
    }

    /// <exception cref="ApplicationNullException"/>
    protected virtual Application GetApplication()
    {
        return Application.Current ?? throw new ApplicationNullException();
    }
}
