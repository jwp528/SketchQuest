using System.Net.Http.Json;
using SketchQuest.Client.Models;

namespace SketchQuest.Client.Services;

public class StoryService
{
    private readonly HttpClient _httpClient;
    private List<Story>? _stories;
    private Story? _currentStory;
    private int _currentSegmentIndex = 0;

    public StoryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Story>> GetStoriesAsync()
    {
        if (_stories == null)
        {
            _stories = await _httpClient.GetFromJsonAsync<List<Story>>("sample-data/stories.json") ?? new();
        }
        return _stories;
    }

    public async Task<Story?> GetStoryByIdAsync(string storyId)
    {
        var stories = await GetStoriesAsync();
        return stories.FirstOrDefault(s => s.Id == storyId);
    }

    public void StartStory(Story story)
    {
        _currentStory = story;
        _currentSegmentIndex = 0;
    }

    public Story? GetCurrentStory() => _currentStory;

    public int GetCurrentSegmentIndex() => _currentSegmentIndex;

    public StorySegment? GetCurrentSegment()
    {
        if (_currentStory == null || _currentSegmentIndex >= _currentStory.Segments.Count)
            return null;

        return _currentStory.Segments[_currentSegmentIndex];
    }

    public bool HasNextSegment()
    {
        if (_currentStory == null)
            return false;

        return _currentSegmentIndex < _currentStory.Segments.Count - 1;
    }

    public void MoveToNextSegment()
    {
        if (HasNextSegment())
        {
            _currentSegmentIndex++;
        }
    }

    public void SaveDrawing(string promptId, string imageDataUrl)
    {
        if (_currentStory == null)
            return;

        var segment = GetCurrentSegment();
        if (segment?.DrawingPrompt?.Id == promptId)
        {
            segment.DrawingPrompt.ImageDataUrl = imageDataUrl;
            segment.DrawingPrompt.CompletedAt = DateTime.Now;
        }
    }

    public int GetProgress()
    {
        if (_currentStory == null || _currentStory.Segments.Count == 0)
            return 0;

        return (int)((double)_currentSegmentIndex / _currentStory.Segments.Count * 100);
    }

    public List<DrawingPrompt> GetCompletedDrawings()
    {
        if (_currentStory == null)
            return new List<DrawingPrompt>();

        return _currentStory.Segments
            .Where(s => s.DrawingPrompt?.IsCompleted == true)
            .Select(s => s.DrawingPrompt!)
            .ToList();
    }

    public void ResetProgress()
    {
        _currentStory = null;
        _currentSegmentIndex = 0;
    }
}
