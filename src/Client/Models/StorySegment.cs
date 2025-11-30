namespace SketchQuest.Client.Models;

public class StorySegment
{
    public int Order { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? PostDrawingContent { get; set; }
    public DrawingPrompt? DrawingPrompt { get; set; }
    public bool HasDrawingPrompt => DrawingPrompt != null;
    public bool HasPostDrawingContent => !string.IsNullOrEmpty(PostDrawingContent);
}
