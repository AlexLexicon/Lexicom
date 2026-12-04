namespace Lexicom.Maui.Amenities.Dialogs;

public interface IPageDialog
{
    /// <exception cref="ArgumentNullException"/>
    Task AlertAsync(string message);
    /// <exception cref="ArgumentNullException"/>
    Task AlertAsync(string? title, string message);
    /// <exception cref="ArgumentNullException"/>
    Task AlertAsync(AlertSettings settings);

    /// <exception cref="ArgumentNullException"/>
    Task<bool> ConfirmAsync(string message);
    /// <exception cref="ArgumentNullException"/>
    Task<bool> ConfirmAsync(string? title, string message);
    /// <exception cref="ArgumentNullException"/>
    Task<bool> ConfirmAsync(ConfirmSettings settings);

    /// <exception cref="ArgumentNullException"/>
    Task<string?> ActionSheetAsync(string? title, params string[] buttons);
    /// <exception cref="ArgumentNullException"/>
    Task<string?> ActionSheetAsync(ActionSheetSettings settings);

    /// <exception cref="ArgumentNullException"/>
    Task<string?> PromptAsync(string? title, string message);
    /// <exception cref="ArgumentNullException"/>
    Task<string?> PromptAsync(PromptSettings settings);
}
