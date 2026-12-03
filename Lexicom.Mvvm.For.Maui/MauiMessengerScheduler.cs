using Lexicom.Mvvm.For.Maui.Exceptions;

namespace Lexicom.Mvvm.For.Maui;

public class MauiMessengerScheduler : IMessengerScheduler
{
    /// <exception cref="DispatcherNullException"/>
    /// <exception cref="DispatchFailedException"/>
    public Task DispatchAsync(ScheduleMessagePriority priority, Func<Task>? dispatchedDelegate)
    {
        if (dispatchedDelegate is not null)
        {
            IDispatcher dispatcher = GetDispatcher();

            //maui dispatchers do not support priorities so every priority (including 'ApplicationIdle')
            //is simply queued onto the ui thread behind any work that is already queued.

            //the delegate is queued on the dispatcher and this method returns immediately without
            //awaiting delivery. the callback is intentionally 'async void' so a faulted delivery is
            //re-raised on the ui thread and reaches the platform's unhandled exception handling,
            //rather than being lost as an unobserved task exception.
            Action callback = async () => await dispatchedDelegate.Invoke();

            if (!dispatcher.Dispatch(callback))
            {
                throw new DispatchFailedException();
            }
        }
        return Task.CompletedTask;
    }

    /// <exception cref="DispatcherNullException"/>
    protected virtual IDispatcher GetDispatcher()
    {
        return Application.Current?.Dispatcher ?? Dispatcher.GetForCurrentThread() ?? throw new DispatcherNullException();
    }
}
