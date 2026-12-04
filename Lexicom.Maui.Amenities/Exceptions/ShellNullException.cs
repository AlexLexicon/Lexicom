namespace Lexicom.Maui.Amenities.Exceptions;

public class ShellNullException() : Exception($"The current MAUI '{nameof(Shell)}' could not be found. Shell navigation can only be used when the application's '{nameof(Window)}' uses a '{nameof(Shell)}' as its page.")
{
}
