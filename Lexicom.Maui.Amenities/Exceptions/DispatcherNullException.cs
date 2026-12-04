namespace Lexicom.Maui.Amenities.Exceptions;

public class DispatcherNullException() : Exception($"A MAUI '{nameof(IDispatcher)}' could not be found. It can only be used once the MAUI '{nameof(Application)}' has been created or when called from a thread that has a dispatcher.")
{
}
