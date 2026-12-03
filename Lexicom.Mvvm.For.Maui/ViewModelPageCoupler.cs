using CommunityToolkit.Mvvm.Input;

namespace Lexicom.Mvvm.For.Maui;

public interface IViewModelPageCoupler<TViewModelService> where TViewModelService : notnull
{
    Type PageType { get; }
    /// <exception cref="ArgumentNullException"/>
    void Couple(TViewModelService viewModel, Page page);
}
public class ViewModelPageCoupler<TViewModelService> : IViewModelPageCoupler<TViewModelService> where TViewModelService : notnull
{
    private readonly IPageNavigationAccessor _pageNavigationAccessor;

    /// <exception cref="ArgumentNullException"/>
    public ViewModelPageCoupler(
        Type pageType, 
        IPageNavigationAccessor pageNavigationAccessor)
    {
        ArgumentNullException.ThrowIfNull(pageType);
        ArgumentNullException.ThrowIfNull(pageNavigationAccessor);

        PageType = pageType;
        _pageNavigationAccessor = pageNavigationAccessor;
    }

    public Type PageType { get; }

    /// <exception cref="ArgumentNullException"/>
    public void Couple(TViewModelService viewModel, Page page)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(page);

        page.BindingContext = viewModel;

        if (viewModel is ICloseableViewModel closeableViewModel)
        {
            closeableViewModel.CloseCommand = new AsyncRelayCommand(() => CloseAsync(page));
        }

        if (viewModel is IShowableViewModel showableViewModel)
        {
            showableViewModel.ShowCommand = new AsyncRelayCommand(() => _pageNavigationAccessor.GetNavigation().PushAsync(page));
        }

        if (viewModel is IShowDialogableViewModel showDialogableViewModel)
        {
            showDialogableViewModel.ShowDialogCommand = new AsyncRelayCommand(() => _pageNavigationAccessor.GetNavigation().PushModalAsync(page));
        }

        //maui pages cannot be hidden so 'IHideableViewModel' is intentionally not coupled.
    }

    /// <exception cref="ArgumentNullException"/>
    protected virtual async Task CloseAsync(Page page)
    {
        ArgumentNullException.ThrowIfNull(page);

        INavigation navigation = page.Navigation;

        if (navigation.ModalStack.LastOrDefault() == page)
        {
            await navigation.PopModalAsync();
        }
        else if (navigation.NavigationStack.LastOrDefault() == page)
        {
            await navigation.PopAsync();
        }
        else if (navigation.NavigationStack.Contains(page))
        {
            navigation.RemovePage(page);
        }
        else if (page.Window is Window window && Application.Current is Application application && application.Windows.Count > 1)
        {
            //the page is the root of a secondary window so closing the page means closing that window.
            application.CloseWindow(window);
        }
    }
}
