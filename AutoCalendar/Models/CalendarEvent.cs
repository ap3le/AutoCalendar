using SQLite;

namespace AutoCalendar.Models;

[Table("CalendarEvents")]
public class CalendarEvent
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    [Indexed]
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}