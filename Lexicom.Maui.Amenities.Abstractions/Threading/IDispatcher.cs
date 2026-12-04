namespace Lexicom.Maui.Amenities.Threading;

public interface IDispatcher
{
    bool IsDispatchRequired { get; }

    /// <exception cref="ArgumentNullException"/>
    bool Dispatch(Action action);
    /// <exception cref="ArgumentNullException"/>
    bool DispatchDelayed(TimeSpan delay, Action action);

    /// <exception cref="ArgumentNullException"/>
    Task DispatchAsync(Action action);
    /// <exception cref="ArgumentNullException"/>
    Task<TResult> DispatchAsync<TResult>(Func<TResult> func);
    /// <exception cref="ArgumentNullException"/>
    Task DispatchAsync(Func<Task> func);
    /// <exception cref="ArgumentNullException"/>
    Task<TResult> DispatchAsync<TResult>(Func<Task<TResult>> func);

    IDispatcherTimer CreateTimer();
}
