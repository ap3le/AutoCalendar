using AutoCalendar.Models;

namespace AutoCalendar.Services;

public class CalendarService
{
    private readonly IDatabaseService _database;

    public CalendarService(IDatabaseService database)
    {
        _database = database;
    }

    public Task<int> AddEventAsync(CalendarEvent item)
    {
        return _database.InsertAsync(item);
    }

    public Task<List<CalendarEvent>> GetEventsAsync()
    {
        return _database.GetAllAsync<CalendarEvent>();
    }

    public Task<int> UpdateEventAsync(CalendarEvent item)
    {
        return _database.UpdateAsync(item);
    }

    public Task<int> DeleteEventAsync(CalendarEvent item)
    {
        return _database.DeleteAsync(item);
    }
}