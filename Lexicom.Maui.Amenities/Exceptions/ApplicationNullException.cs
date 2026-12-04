namespace Lexicom.Maui.Amenities.Exceptions;

public class ApplicationNullException() : Exception($"The MAUI '{nameof(Application)}' could not be found. It can only be used once the MAUI '{nameof(Application)}' has been created.")
{
}
