namespace Lexicom.Maui.Amenities.Dialogs;

public class PromptSettings
{
    public string? Title { get; set; }
    public string? Message { get; set; }
    public string Accept { get; set; } = "OK";
    public string Cancel { get; set; } = "Cancel";
    public string? Placeholder { get; set; }
    public string? InitialValue { get; set; }
    //-1 means there is no limit
    public int MaxLength { get; set; } = -1;
    public PromptKeyboard Keyboard { get; set; } = PromptKeyboard.Default;
}
