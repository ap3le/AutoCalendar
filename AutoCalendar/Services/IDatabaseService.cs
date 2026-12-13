using System.Linq.Expressions;

namespace AutoCalendar.Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    Task<List<T>> GetAllAsync<T>()
        where T : new();

    Task<T> GetByIdAsync<T>(int id)
        where T : new();

    Task<int> InsertAsync<T>(T item);

    Task<int> UpdateAsync<T>(T item);

    Task<int> DeleteAsync<T>(T item);
    
    Task<List<T>> GetWhereAsync<T>(
        Expression<Func<T, bool>> predicate)
        where T : new();
}