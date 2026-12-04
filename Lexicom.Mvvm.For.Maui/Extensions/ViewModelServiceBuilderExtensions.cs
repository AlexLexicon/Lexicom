using System.Diagnostics;
using System.Reflection;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Lexicom.Mvvm.For.Maui.Extensions;

public static class ViewModelServiceBuilderExtensions
{
    /// <param name="isViewModelDisposedWhenClosed">
    /// When the page has left for good (it is no longer in any navigation stack or its window was destroyed) the view model
    /// is unregistered from the messengers, the page's binding context is cleared and the view model is disposed if it is <see cref="IDisposable"/>.
    /// This never applies to singleton view models. Turn it off for a view model whose page is deliberately shown again after it has closed.
    /// </param>
    /// <exception cref="ArgumentNullException"/>
    public static IViewModelServiceBuilder ForPage<TPage>(this IViewModelServiceBuilder builder, bool isViewModelDisposedWhenClosed = true) where TPage : Page
    {
        ArgumentNullException.ThrowIfNull(builder);

        MethodInfo forPageGenericMethod = ForPageMethod.MakeGenericMethod(builder.ServiceType, builder.ImplementationType);

        forPageGenericMethod.Invoke(null,
        [
            builder,
            typeof(TPage),
            isViewModelDisposedWhenClosed,
        ]);

        return builder;
    }

    private static MethodInfo ForPageMethod => field ??= typeof(ViewModelServiceBuilderExtensions).GetMethod(nameof(ForPageGeneric), BindingFlags.NonPublic | BindingFlags.Static)!;
    private static void ForPageGeneric<TViewModelService, TViewModelImplementation>(IViewModelServiceBuilder builder, Type pageType, bool isViewModelDisposedWhenClosed) where TViewModelService : notnull where TViewModelImplementation : class, TViewModelService
    {
        builder.Services.AddSingleton<IViewModelPageCoupler<TViewModelImplementation>>(CreateViewModelPageCoupler<TViewModelImplementation>);

        if (typeof(TViewModelService) != typeof(TViewModelImplementation))
        {
            builder.Services.AddSingleton<IViewModelPageCoupler<TViewModelService>>(CreateViewModelPageCoupler<TViewModelService>);
        }

        //registering the page itself allows it to be injected and allows shell routes
        //(Routing.RegisterRoute) to resolve the page with its view model already coupled.
        //the page is registered as transient and only reused when the view model is a singleton. like the coupler,
        //this reads the lifetime when the page is resolved so the page always follows the view model's final lifetime
        //(a page that outlived its disposed view model would otherwise be shown again with nothing bound to it).
        builder.Services.TryAddSingleton<SingletonPageContainer<TViewModelImplementation>>();
        builder.Services.Add(new ServiceDescriptor(pageType, sp =>
        {
            if (builder.ServiceLifetime is ServiceLifetime.Singleton)
            {
                return sp
                    .GetRequiredService<SingletonPageContainer<TViewModelImplementation>>()
                    .GetOrCreate(() => CreateCoupledPage<TViewModelImplementation>(sp));
            }

            return CreateCoupledPage<TViewModelImplementation>(sp);
        }, ServiceLifetime.Transient));

        ViewModelPageCoupler<TViewModel> CreateViewModelPageCoupler<TViewModel>(IServiceProvider provider) where TViewModel : notnull
        {
            //a singleton view model (and its page) is meant to be shown again so it is never disposed.
            bool isDisposedWhenClosed = isViewModelDisposedWhenClosed && builder.ServiceLifetime is not ServiceLifetime.Singleton;

            var logger = provider.GetRequiredService<ILogger<ViewModelPageCoupler<TViewModel>>>();
            var pageNavigationAccessor = provider.GetRequiredService<IPageNavigationAccessor>();
            var messenger = provider.GetServices<IMessenger>();

            return new ViewModelPageCoupler<TViewModel>(pageType, isDisposedWhenClosed, logger, pageNavigationAccessor, messenger);
        }
    }

    private static Page CreateCoupledPage<TViewModelImplementation>(IServiceProvider sp) where TViewModelImplementation : class
    {
        var viewModelFactory = sp.GetRequiredService<IViewModelFactory>();

        if (viewModelFactory is not MauiViewModelFactory mauiViewModelFactory)
        {
            throw new NotSupportedException($"The '{nameof(IViewModelFactory)}' ('{viewModelFactory?.GetType()?.Name ?? "null"}') must be of the type '{nameof(MauiViewModelFactory)}' in order to couple a page to a view model.");
        }

        mauiViewModelFactory.CreateViewModelAndTryCouplePage<TViewModelImplementation>(out Page? page);

        if (page is null)
        {
            throw new UnreachableException($"The page was null but that shouldn't be possible because the {nameof(IViewModelPageCoupler<>)} was registered.");
        }

        return page;
    }

    private sealed class SingletonPageContainer<TViewModelImplementation>
    {
        private readonly Lock _lock = new();
        private Page? _page;

        public Page GetOrCreate(Func<Page> createPage)
        {
            lock (_lock)
            {
                return _page ??= createPage.Invoke();
            }
        }
    }
}
