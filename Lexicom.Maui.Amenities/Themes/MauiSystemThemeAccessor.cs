namespace Lexicom.Maui.Amenities.Themes;

public class MauiSystemThemeAccessor : ISystemThemeAccessor
{
    public SystemTheme GetSystemTheme()
    {
        IAppInfo appInfo = GetAppInfo();

        AppTheme appTheme = appInfo.RequestedTheme;

        return appTheme switch
        {
            AppTheme.Unspecified => SystemTheme.Unspecified,
            AppTheme.Light => SystemTheme.Light,
            AppTheme.Dark => SystemTheme.Dark,
            _ => throw new NotImplementedException($"The '{nameof(SystemTheme)}' for the '{nameof(AppTheme)}' value '{appTheme}' is not implemented."),
        };
    }

    protected virtual IAppInfo GetAppInfo()
    {
        return AppInfo.Current;
    }
}
