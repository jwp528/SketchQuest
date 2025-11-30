namespace SketchQuest.Client.Models;

public class DrawingPrompt
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageDataUrl { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsCompleted => ImageDataUrl != null;
}
