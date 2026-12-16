using System.Text.Json.Serialization;

namespace AutoCalendar.Models.AI;

public class CalendarEventDraft
{
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; set; }

    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; set; }

    [JsonPropertyName("location")]
    public string? Location { get; set; }

    [JsonPropertyName("action")]
    public string? Action { get; set; }
}