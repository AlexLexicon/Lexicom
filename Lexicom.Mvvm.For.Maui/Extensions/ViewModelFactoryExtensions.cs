using Lexicom.Mvvm.For.Maui.Exceptions;

namespace Lexicom.Mvvm.For.Maui.Extensions;

public static class ViewModelFactoryExtensions
{
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="NotSupportedException"/>
    /// <exception cref="PageNotCoupledException"/>
    public static Page CreatePage<TViewModel>(this IViewModelFactory viewModelFactory) where TViewModel : notnull
    {
        ArgumentNullException.ThrowIfNull(viewModelFactory);

        if (viewModelFactory is not MauiViewModelFactory mauiViewModelFactory)
        {
            throw new NotSupportedException($"The '{nameof(IViewModelFactory)}' ('{viewModelFactory.GetType().Name}') must be of the type '{nameof(MauiViewModelFactory)}' in order to create a page for a view model.");
        }

        mauiViewModelFactory.CreateViewModelAndTryCouplePage<TViewModel>(out Page? page);

        if (page is null)
        {
            throw new PageNotCoupledException(typeof(TViewModel));
        }

        return page;
    }
}
