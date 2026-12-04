using Lexicom.Maui.Amenities.Dialogs.Extensions;
using Lexicom.Maui.Amenities.Exceptions;

namespace Lexicom.Maui.Amenities.Dialogs;

public class MauiPageDialog : IPageDialog
{
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task AlertAsync(string message) => AlertAsync(null, message);
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task AlertAsync(string? title, string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return AlertAsync(new AlertSettings
        {
            Title = title,
            Message = message,
        });
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task AlertAsync(AlertSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Page page = GetPage();

        return page.DisplayAlertAsync(settings.Title, settings.Message, settings.Cancel);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task<bool> ConfirmAsync(string message) => ConfirmAsync(null, message);
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task<bool> ConfirmAsync(string? title, string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return ConfirmAsync(new ConfirmSettings
        {
            Title = title,
            Message = message,
        });
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task<bool> ConfirmAsync(ConfirmSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Page page = GetPage();

        return page.DisplayAlertAsync(settings.Title, settings.Message, settings.Accept, settings.Cancel);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task<string?> ActionSheetAsync(string? title, params string[] buttons)
    {
        ArgumentNullException.ThrowIfNull(buttons);

        return ActionSheetAsync(new ActionSheetSettings
        {
            Title = title,
            Buttons = buttons,
        });
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public async Task<string?> ActionSheetAsync(ActionSheetSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Page page = GetPage();

        return await page.DisplayActionSheetAsync(settings.Title, settings.Cancel, settings.Destruction, [.. settings.Buttons]);
    }

    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public Task<string?> PromptAsync(string? title, string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return PromptAsync(new PromptSettings
        {
            Title = title,
            Message = message,
        });
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="PageNullException"/>
    public async Task<string?> PromptAsync(PromptSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Page page = GetPage();

        Keyboard keyboard = settings.Keyboard switch
        {
            PromptKeyboard.Default => Keyboard.Default,
            PromptKeyboard.Text => Keyboard.Text,
            PromptKeyboard.Numeric => Keyboard.Numeric,
            PromptKeyboard.Email => Keyboard.Email,
            PromptKeyboard.Telephone => Keyboard.Telephone,
            PromptKeyboard.Url => Keyboard.Url,
            PromptKeyboard.Chat => Keyboard.Chat,
            PromptKeyboard.Plain => Keyboard.Plain,
            _ => throw new NotImplementedException($"The '{nameof(Keyboard)}' for the '{nameof(PromptKeyboard)}' value '{settings.Keyboard}' is not implemented."),
        };

        //maui returns null when the prompt is cancelled
        return await page.DisplayPromptAsync(settings.Title, settings.Message, settings.Accept, settings.Cancel, settings.Placeholder, settings.MaxLength, keyboard, settings.InitialValue ?? string.Empty);
    }

    /// <exception cref="PageNullException"/>
    protected virtual Page GetPage()
    {
        IReadOnlyList<Window>? windows = Application.Current?.Windows;

        Window? window = windows?.FirstOrDefault(w => w.IsActivated) ?? windows?.FirstOrDefault();

        Page? rootPage = window?.Page;

        if (rootPage is null)
        {
            throw new PageNullException();
        }

        //when a modal page is being displayed the dialog
        //should be shown on top of it rather than underneath it
        return rootPage.Navigation.ModalStack.LastOrDefault() ?? rootPage;
    }
}
