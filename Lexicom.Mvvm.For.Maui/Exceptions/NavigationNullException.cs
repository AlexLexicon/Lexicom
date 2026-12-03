namespace Lexicom.Mvvm.For.Maui.Exceptions;

public class NavigationNullException() : Exception($"A MAUI '{nameof(INavigation)}' could not be found because there is no '{nameof(Window)}' with a root '{nameof(Page)}'. Pages can only be shown once the MAUI '{nameof(Application)}' has created a window.")
{
}
