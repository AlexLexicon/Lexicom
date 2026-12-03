namespace Lexicom.Mvvm.For.Maui.Exceptions;

public class DispatcherNullException() : Exception($"A MAUI '{nameof(IDispatcher)}' could not be found. Messages can only be scheduled once the MAUI '{nameof(Application)}' has been created or when called from a thread that has a dispatcher.")
{
}
