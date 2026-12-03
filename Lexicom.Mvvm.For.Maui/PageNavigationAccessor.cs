using Lexicom.Mvvm.For.Maui.Exceptions;

namespace Lexicom.Mvvm.For.Maui;

public interface IPageNavigationAccessor
{
    /// <exception cref="NavigationNullException"/>
    INavigation GetNavigation();
}
public class PageNavigationAccessor : IPageNavigationAccessor
{
    /// <exception cref="NavigationNullException"/>
    public virtual INavigation GetNavigation()
    {
        IReadOnlyList<Window>? windows = Application.Current?.Windows;

        Window? window = windows?.FirstOrDefault(w => w.IsActivated) ?? windows?.FirstOrDefault();

        Page? rootPage = window?.Page;

        if (rootPage is null)
        {
            throw new NavigationNullException();
        }

        //when a modal page is being displayed new pages should be shown on top of it
        //rather than underneath it on the root navigation stack.
        Page page = rootPage.Navigation.ModalStack.LastOrDefault() ?? rootPage;

        return page.Navigation;
    }
}
