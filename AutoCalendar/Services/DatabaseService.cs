using System.Linq.Expressions;
using SQLite;
using AutoCalendar.Models;

namespace AutoCalendar.Services;

public class DatabaseService : IDatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    private readonly Lazy<Task> _initialization;

    public DatabaseService()
    {
        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "AppDatabase.db3"
        );

        _database = new SQLiteAsyncConnection(dbPath);

        _initialization = new Lazy<Task>(
            CreateTablesAsync
        );
    }

    private async Task CreateTablesAsync()
    {
        // await _database.CreateTableAsync<>();
        await _database.CreateTableAsync<CalendarEvent>();

        // Add additional tables here
    }

    public Task InitializeAsync()
    {
        return _initialization.Value;
    }

    public async Task<List<T>> GetAllAsync<T>()
        where T : new()
    {
        await InitializeAsync();

        return await _database.Table<T>().ToListAsync();
    }

    public async Task<T> GetByIdAsync<T>(int id)
        where T : new()
    {
        await InitializeAsync();

        return await _database.GetAsync<T>(id);
    }

    public async Task<int> InsertAsync<T>(T item)
    {
        await InitializeAsync();

        return await _database.InsertAsync(item);
    }

    public async Task<int> UpdateAsync<T>(T item)
    {
        await InitializeAsync();

        return await _database.UpdateAsync(item);
    }

    public async Task<int> DeleteAsync<T>(T item)
    {
        await InitializeAsync();

        return await _database.DeleteAsync(item);
    }
    
    public async Task<List<T>> GetWhereAsync<T>(
        Expression<Func<T, bool>> predicate)
        where T : new()
    {
        await InitializeAsync();

        return await _database
            .Table<T>()
            .Where(predicate)
            .ToListAsync();
    }
}