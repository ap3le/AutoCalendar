namespace AutoCalendar.Services.AI;

public interface IAIService
{
    Task<T> GenerateStructuredAsync<T>(
        string prompt,
        object schema,
        CancellationToken cancellationToken = default)
        where T : class;
}