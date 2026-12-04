using IMauiDispatcherTimer = Microsoft.Maui.Dispatching.IDispatcherTimer;

namespace Lexicom.Maui.Amenities.Threading;

public class MauiDispatcherTimer : IDispatcherTimer
{
    private readonly IMauiDispatcherTimer _dispatcherTimer;

    /// <exception cref="ArgumentNullException"/>
    public MauiDispatcherTimer(IMauiDispatcherTimer dispatcherTimer)
    {
        ArgumentNullException.ThrowIfNull(dispatcherTimer);

        _dispatcherTimer = dispatcherTimer;

        //the tick is re-raised so that subscribers receive this
        //timer as the sender rather than the actual maui timer
        _dispatcherTimer.Tick += OnTick;
    }

    public event EventHandler? Tick;

    public TimeSpan Interval
    {
        get => _dispatcherTimer.Interval;
        set => _dispatcherTimer.Interval = value;
    }

    public bool IsRepeating
    {
        get => _dispatcherTimer.IsRepeating;
        set => _dispatcherTimer.IsRepeating = value;
    }

    public bool IsRunning => _dispatcherTimer.IsRunning;

    public void Start() => _dispatcherTimer.Start();
    public void Stop() => _dispatcherTimer.Stop();

    private void OnTick(object? sender, EventArgs e) => Tick?.Invoke(this, e);
}
