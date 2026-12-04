namespace Lexicom.Mvvm.For.Maui;

/*
 * watches a page and invokes a callback once, when the page has left for good. a page has
 * left for good when it is no longer in any navigation stack (it was popped, removed, popped
 * to root, popped from the modal stack or replaced as a window's page) or when its window
 * is destroyed. a page that is only covered by another pushed page has not left.
 *
 * the observer is kept alive by the page's events so it lives exactly as long as the page.
 */
internal sealed class PageClosedObserver
{
    private readonly Page _page;
    private readonly Action _onClosed;

    private Window? _window;
    private bool _hasHadParent;
    private bool _isWaitingForUnload;
    private bool _isClosed;

    /// <exception cref="ArgumentNullException"/>
    public PageClosedObserver(Page page, Action onClosed)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(onClosed);

        _page = page;
        _onClosed = onClosed;
        _hasHadParent = page.Parent is not null;

        _page.ParentChanged += OnParentChanged;
        _page.PropertyChanged += OnPagePropertyChanged;

        UpdateWindow();
    }

    private void OnParentChanged(object? sender, EventArgs e)
    {
        if (_page.Parent is not null)
        {
            _hasHadParent = true;

            //the page was put back into a navigation stack before it finished leaving.
            StopWaitingForUnload();

            return;
        }

        if (!_hasHadParent)
        {
            return;
        }

        //a navigation page removes a popped page from its stack before the platform has
        //animated it off the screen, so a page that is still loaded is only closed once it
        //has unloaded. this keeps the view model's cleanup from changing a page that is
        //still visible.
        if (_page.IsLoaded && _page.Handler is not null)
        {
            WaitForUnload();
        }
        else
        {
            Close();
        }
    }

    private void WaitForUnload()
    {
        if (_isWaitingForUnload)
        {
            return;
        }

        _isWaitingForUnload = true;

        _page.Unloaded += OnUnloadedWhileLeaving;
        _page.HandlerChanged += OnHandlerChangedWhileLeaving;
    }

    private void StopWaitingForUnload()
    {
        if (!_isWaitingForUnload)
        {
            return;
        }

        _isWaitingForUnload = false;

        _page.Unloaded -= OnUnloadedWhileLeaving;
        _page.HandlerChanged -= OnHandlerChangedWhileLeaving;
    }

    private void OnUnloadedWhileLeaving(object? sender, EventArgs e)
    {
        CloseIfStillWithoutParent();
    }

    private void OnHandlerChangedWhileLeaving(object? sender, EventArgs e)
    {
        //a page whose handler is disconnected will never raise unloaded.
        if (_page.Handler is null)
        {
            CloseIfStillWithoutParent();
        }
    }

    private void CloseIfStillWithoutParent()
    {
        if (_page.Parent is null)
        {
            Close();
        }
        else
        {
            StopWaitingForUnload();
        }
    }

    private void OnPagePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VisualElement.Window))
        {
            UpdateWindow();
        }
    }

    private void UpdateWindow()
    {
        Window? window = _page.Window;

        if (ReferenceEquals(window, _window))
        {
            return;
        }

        if (_window is not null)
        {
            _window.Destroying -= OnWindowDestroying;
        }

        _window = window;

        if (_window is not null)
        {
            _window.Destroying += OnWindowDestroying;
        }
    }

    private void OnWindowDestroying(object? sender, EventArgs e)
    {
        Close();
    }

    private void Close()
    {
        if (_isClosed)
        {
            return;
        }

        _isClosed = true;

        StopWaitingForUnload();

        _page.ParentChanged -= OnParentChanged;
        _page.PropertyChanged -= OnPagePropertyChanged;

        _window?.Destroying -= OnWindowDestroying;
        _window = null;

        _onClosed.Invoke();
    }
}
