namespace Lexicom.Maui.Amenities.Navigation;

public interface IShellNavigator
{
    string? GetCurrentLocation();

    /// <exception cref="ArgumentNullException"/>
    Task GoToAsync(string route);
    /// <exception cref="ArgumentNullException"/>
    Task GoToAsync(string route, bool animate);
    /// <exception cref="ArgumentNullException"/>
    Task GoToAsync(string route, IDictionary<string, object> parameters);
    /// <exception cref="ArgumentNullException"/>
    Task GoToAsync(string route, bool animate, IDictionary<string, object> parameters);

    Task GoBackAsync();
    Task GoBackAsync(bool animate);
}
