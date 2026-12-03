namespace Anonymazer.Models;

public class DetectorSettingsRequest
{
    public List<string> EnabledDetectors { get; set; } = new();
}