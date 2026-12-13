using AutoCalendar.Models;

namespace AutoCalendar.Services;

public class UserService
{
    private readonly IDatabaseService _database;
    private readonly PasswordService _passwordService;

    public UserService(
        IDatabaseService database,
        PasswordService passwordService)
    {
        _database = database;
        _passwordService = passwordService;
    }

    // Register
    public async Task<bool> RegisterAsync(
        string username,
        string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        if (password.Length < 15)
            return false;

        username = username.Trim().ToLowerInvariant();

        var existingUser = await GetUserByUsernameAsync(username);

        if (existingUser != null)
            return false;

        var (hash, salt) = await Task.Run(
            () => _passwordService.HashPassword(password));

        var user = new User
        {
            Username = username,
            PasswordHash = hash,
            PasswordSalt = salt,
            CreatedAt = DateTime.UtcNow
        };

        return await _database.InsertAsync(user) > 0;
    }

    // Login
    public async Task<int?> LoginAsync(
        string username,
        string password)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrEmpty(password))
        {
            return null;
        }

        var user = await GetUserByUsernameAsync(username);

        if (user == null)
            return null;

        bool isValid = await Task.Run(() =>
            _passwordService.VerifyPassword(
                password,
                user.PasswordHash,
                user.PasswordSalt
            ));

        return isValid ? user.Id : null;
    }

    // Find user
    private async Task<User?> GetUserByUsernameAsync(
        string username)
    {
        username = username.Trim().ToLowerInvariant();

        var users = await _database.GetWhereAsync<User>(
            user => user.Username == username
        );

        return users.FirstOrDefault();
    }
}