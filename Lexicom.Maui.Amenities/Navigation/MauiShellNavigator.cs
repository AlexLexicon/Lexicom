using Lexicom.Maui.Amenities.Exceptions;

namespace Lexicom.Maui.Amenities.Navigation;

public class MauiShellNavigator : IShellNavigator
{
    //'..' is the maui shell route for navigating backwards
    private const string BACKWARDS_ROUTE = "..";

    /// <exception cref="ShellNullException"/>
    public string? GetCurrentLocation()
    {
        Shell shell = GetShell();

        return shell.CurrentState?.Location?.OriginalString;
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="ShellNullException"/>
    public Task GoToAsync(string route)
    {
        ArgumentNullException.ThrowIfNull(route);

        Shell shell = GetShell();

        return shell.GoToAsync(route);
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="ShellNullException"/>
    public Task GoToAsync(string route, bool animate)
    {
        ArgumentNullException.ThrowIfNull(route);

        Shell shell = GetShell();

        return shell.GoToAsync(route, animate);
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="ShellNullException"/>
    public Task GoToAsync(string route, IDictionary<string, object> parameters)
    {
        ArgumentNullException.ThrowIfNull(route);
        ArgumentNullException.ThrowIfNull(parameters);

        Shell shell = GetShell();

        return shell.GoToAsync(route, parameters);
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="ShellNullException"/>
    public Task GoToAsync(string route, bool animate, IDictionary<string, object> parameters)
    {
        ArgumentNullException.ThrowIfNull(route);
        ArgumentNullException.ThrowIfNull(parameters);

        Shell shell = GetShell();

        return shell.GoToAsync(route, animate, parameters);
    }

    /// <exception cref="ShellNullException"/>
    public Task GoBackAsync() => GoToAsync(BACKWARDS_ROUTE);
    /// <exception cref="ShellNullException"/>
    public Task GoBackAsync(bool animate) => GoToAsync(BACKWARDS_ROUTE, animate);

    /// <exception cref="ShellNullException"/>
    protected virtual Shell GetShell()
    {
        return Shell.Current ?? throw new ShellNullException();
    }
}
