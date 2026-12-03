using Lexicom.Mvvm.Extensions;
using Lexicom.Supports.Maui;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Lexicom.Mvvm.For.Maui.Extensions;

public static class MauiServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IMauiServiceBuilder AddMvvm(this IMauiServiceBuilder builder, Action<IMvvmServiceBuilder>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddLexicomMvvm(configure);

        builder.Services.AddSingleton<IMessengerScheduler, MauiMessengerScheduler>();

        builder.Services.TryAddSingleton<IPageNavigationAccessor, PageNavigationAccessor>();

        builder.Services.Replace(new ServiceDescriptor(typeof(IViewModelFactory), typeof(MauiViewModelFactory), ServiceLifetime.Singleton));

        return builder;
    }
}
