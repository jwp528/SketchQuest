namespace SketchQuest.Client.Models;

public class Story
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public List<StorySegment> Segments { get; set; } = new();
    public string Category { get; set; } = string.Empty;
    public int EstimatedMinutes { get; set; }
    public int TotalDrawingPrompts => Segments.Count(s => s.HasDrawingPrompt);
}
