namespace Lexicom.Mvvm.For.Maui.Exceptions;

public class DispatchFailedException() : Exception($"The MAUI '{nameof(IDispatcher)}' failed to queue the scheduled message onto the UI thread.")
{
}
