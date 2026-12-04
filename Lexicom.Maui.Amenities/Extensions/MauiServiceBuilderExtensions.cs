using Lexicom.Maui.Amenities.Dialogs;
using Lexicom.Maui.Amenities.Navigation;
using Lexicom.Maui.Amenities.Themes;
using Lexicom.Maui.Amenities.Threading;
using Lexicom.Supports.Maui;

namespace Lexicom.Maui.Amenities.Extensions;

public static class MauiServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IMauiServiceBuilder AddAmenities(this IMauiServiceBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddSingleton<IPageDialog, MauiPageDialog>();
        builder.Services.AddSingleton<IShellNavigator, MauiShellNavigator>();
        builder.Services.AddSingleton<ISystemThemeAccessor, MauiSystemThemeAccessor>();
        builder.Services.AddSingleton<IThemeApplicator, MauiThemeApplicator>();
        builder.Services.AddSingleton<IThemeProvider, MauiThemeProvider>();

        //the parameterless constructor is used so the application's dispatcher is looked up when it is
        //needed rather than resolving the maui dispatcher (which is scoped to a window) from the container
        builder.Services.AddSingleton<Threading.IDispatcher>(_ => new MauiDispatcher());

        return builder;
    }
}
