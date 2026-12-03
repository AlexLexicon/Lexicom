using System.Diagnostics;
using System.Reflection;

namespace Lexicom.Mvvm.For.Maui.Extensions;

public static class ViewModelServiceBuilderExtensions
{
    /// <exception cref="ArgumentNullException"/>
    public static IViewModelServiceBuilder ForPage<TPage>(this IViewModelServiceBuilder builder) where TPage : Page
    {
        ArgumentNullException.ThrowIfNull(builder);

        MethodInfo forPageGenericMethod = ForPageMethod.MakeGenericMethod(builder.ServiceType, builder.ImplementationType);

        forPageGenericMethod.Invoke(null,
        [
            builder,
            typeof(TPage)
        ]);

        return builder;
    }

    private static MethodInfo ForPageMethod => field ??= typeof(ViewModelServiceBuilderExtensions).GetMethod(nameof(ForPageGeneric), BindingFlags.NonPublic | BindingFlags.Static)!;
    private static void ForPageGeneric<TViewModelService, TViewModelImplementation>(IViewModelServiceBuilder builder, Type pageType) where TViewModelService : notnull where TViewModelImplementation : class, TViewModelService
    {
        builder.Services.AddSingleton<IViewModelPageCoupler<TViewModelImplementation>>(sp =>
        {
            return new ViewModelPageCoupler<TViewModelImplementation>(pageType, sp.GetRequiredService<IPageNavigationAccessor>());
        });

        if (typeof(TViewModelService) != typeof(TViewModelImplementation))
        {
            builder.Services.AddSingleton<IViewModelPageCoupler<TViewModelService>>(sp =>
            {
                return new ViewModelPageCoupler<TViewModelService>(pageType, sp.GetRequiredService<IPageNavigationAccessor>());
            });
        }

        //registering the page itself allows it to be injected and allows shell routes
        //(Routing.RegisterRoute) to resolve the page with its view model already coupled.
        builder.Services.Add(new ServiceDescriptor(pageType, sp =>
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
        }, builder.ServiceLifetime));
    }
}
