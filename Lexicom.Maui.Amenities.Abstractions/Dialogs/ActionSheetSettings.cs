namespace Lexicom.Maui.Amenities.Dialogs;

public class ActionSheetSettings
{
    public string? Title { get; set; }
    public string? Cancel { get; set; } = "Cancel";
    public string? Destruction { get; set; }
    public IList<string> Buttons { get; set; } = [];
}
