namespace Lexicom.Maui.Amenities.Exceptions;

public class PageNullException() : Exception($"A MAUI '{nameof(Page)}' could not be found to display the dialog on. Dialogs can only be displayed once a '{nameof(Window)}' with a '{nameof(Page)}' has been created.")
{
}
