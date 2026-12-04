namespace Lexicom.Maui.Amenities.Threading;

public interface IDispatcherTimer
{
    event EventHandler? Tick;

    TimeSpan Interval { get; set; }
    bool IsRepeating { get; set; }
    bool IsRunning { get; }

    void Start();
    void Stop();
}
