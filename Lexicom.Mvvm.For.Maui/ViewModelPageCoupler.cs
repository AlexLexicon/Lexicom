using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;

namespace Lexicom.Mvvm.For.Maui;

public interface IViewModelPageCoupler<TViewModelService> where TViewModelService : notnull
{
    Type PageType { get; }
    /// <exception cref="ArgumentNullException"/>
    void Couple(TViewModelService viewModel, Page page);
}
public class ViewModelPageCoupler<TViewModelService> : IViewModelPageCoupler<TViewModelService> where TViewModelService : notnull
{
    private readonly ILogger<ViewModelPageCoupler<TViewModelService>> _logger;
    private readonly IPageNavigationAccessor _pageNavigationAccessor;
    private readonly IMessenger[] _messengers;

    /// <exception cref="ArgumentNullException"/>
    public ViewModelPageCoupler(
        Type pageType,
        bool isViewModelDisposedWhenClosed,
        ILogger<ViewModelPageCoupler<TViewModelService>> logger,
        IPageNavigationAccessor pageNavigationAccessor,
        IEnumerable<IMessenger> messengers)
    {
        ArgumentNullException.ThrowIfNull(pageType);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(pageNavigationAccessor);
        ArgumentNullException.ThrowIfNull(messengers);

        PageType = pageType;
        IsViewModelDisposedWhenClosed = isViewModelDisposedWhenClosed;

        _logger = logger;
        _pageNavigationAccessor = pageNavigationAccessor;
        _messengers = messengers.ToArray();
    }

    public Type PageType { get; }
    public bool IsViewModelDisposedWhenClosed { get; }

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
            showableViewModel.ShowCommand = new AsyncRelayCommand(() =>
            {
                return _pageNavigationAccessor
                    .GetNavigation()
                    .PushAsync(page);
            });
        }

        if (viewModel is IShowDialogableViewModel showDialogableViewModel)
        {
            showDialogableViewModel.ShowDialogCommand = new AsyncRelayCommand(() =>
            {
                return _pageNavigationAccessor
                    .GetNavigation()
                    .PushModalAsync(page);
            });
        }

        if (viewModel is IHideableViewModel)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("The view model of the type '{ViewModelType}' implements the '{HideableViewModelInterface}' interface but MAUI does not support hiding view models.", viewModel.GetType().FullName, nameof(IHideableViewModel));
            }
        }

        if (IsViewModelDisposedWhenClosed)
        {
            //showing a maui page does not wait for it to close so whoever showed it
            //cannot clean up the view model. a page also often leaves without its close
            //command (for example the back button) so the page itself is watched instead.
            _ = new PageClosedObserver(page, () => OnPageClosed(viewModel, page));
        }
    }

    /// <summary>
    /// Called once when a coupled page has left for good (it is no longer in any navigation stack or its window was destroyed).
    /// </summary>
    /// <exception cref="ArgumentNullException"/>
    protected virtual void OnPageClosed(TViewModelService viewModel, Page page)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(page);

        //this undoes the messenger registrations made when the view model was created
        //(async registrations are made on the same messenger so they are removed too).
        foreach (IMessenger messenger in _messengers)
        {
            messenger.UnregisterAll(viewModel);
        }

        //the binding context is cleared before disposing so the page's
        //bindings do not react to anything the view model does while disposing.
        if (ReferenceEquals(page.BindingContext, viewModel))
        {
            page.BindingContext = null;
        }

        if (viewModel is IDisposable disposable)
        {
            disposable.Dispose();
        }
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
        else if (page.Window is Window window && Application.Current is Application application && application.Windows.Count is > 1)
        {
            //the page is the root of a secondary window so closing the page means closing that window.
            application.CloseWindow(window);
        }
    }
}
