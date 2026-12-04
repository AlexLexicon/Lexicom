using Lexicom.Maui.Amenities.Exceptions;
using IMauiDispatcher = Microsoft.Maui.Dispatching.IDispatcher;
using IMauiDispatcherTimer = Microsoft.Maui.Dispatching.IDispatcherTimer;

namespace Lexicom.Maui.Amenities.Threading;

public class MauiDispatcher : IDispatcher
{
    private readonly IMauiDispatcher? _dispatcher;

    //when no dispatcher is given the application's dispatcher is looked up every time
    //it is needed because it may not exist yet when this service is created.
    public MauiDispatcher()
    {
    }
    /// <exception cref="ArgumentNullException"/>
    public MauiDispatcher(IMauiDispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);

        _dispatcher = dispatcher;
    }

    /// <exception cref="DispatcherNullException"/>
    public bool IsDispatchRequired
    {
        get
        {
            IMauiDispatcher dispatcher = GetDispatcher();

            return dispatcher.IsDispatchRequired;
        }
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="DispatcherNullException"/>
    public bool Dispatch(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        IMauiDispatcher dispatcher = GetDispatcher();

        return dispatcher.Dispatch(action);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="DispatcherNullException"/>
    public bool DispatchDelayed(TimeSpan delay, Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        IMauiDispatcher dispatcher = GetDispatcher();

        return dispatcher.DispatchDelayed(delay, action);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="DispatcherNullException"/>
    public Task DispatchAsync(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        IMauiDispatcher dispatcher = GetDispatcher();

        return dispatcher.DispatchAsync(action);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="DispatcherNullException"/>
    public Task<TResult> DispatchAsync<TResult>(Func<TResult> func)
    {
        ArgumentNullException.ThrowIfNull(func);

        IMauiDispatcher dispatcher = GetDispatcher();

        return dispatcher.DispatchAsync(func);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="DispatcherNullException"/>
    public Task DispatchAsync(Func<Task> func)
    {
        ArgumentNullException.ThrowIfNull(func);

        IMauiDispatcher dispatcher = GetDispatcher();

        return dispatcher.DispatchAsync(func);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="DispatcherNullException"/>
    public Task<TResult> DispatchAsync<TResult>(Func<Task<TResult>> func)
    {
        ArgumentNullException.ThrowIfNull(func);

        IMauiDispatcher dispatcher = GetDispatcher();

        return dispatcher.DispatchAsync(func);
    }

    /// <exception cref="DispatcherNullException"/>
    public IDispatcherTimer CreateTimer()
    {
        IMauiDispatcher dispatcher = GetDispatcher();

        IMauiDispatcherTimer timer = dispatcher.CreateTimer();

        return new MauiDispatcherTimer(timer);
    }

    /// <exception cref="DispatcherNullException"/>
    protected virtual IMauiDispatcher GetDispatcher()
    {
        return _dispatcher ?? Application.Current?.Dispatcher ?? Dispatcher.GetForCurrentThread() ?? throw new DispatcherNullException();
    }
}
