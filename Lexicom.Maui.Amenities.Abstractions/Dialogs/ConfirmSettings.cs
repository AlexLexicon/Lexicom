namespace Lexicom.Maui.Amenities.Dialogs;

public class ConfirmSettings
{
    public string? Title { get; set; }
    public string? Message { get; set; }
    public string Accept { get; set; } = "Yes";
    public string Cancel { get; set; } = "No";
}
