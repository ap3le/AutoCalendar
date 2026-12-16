namespace AutoCalendar.Configuration;

public static class AIConstants
{
    public const string BaseUrl =
        "https://generativelanguage.googleapis.com/v1beta";

    public const string Model = "gemini-3.1-flash-lite";

    public const string ApiKeyEnvironmentVariable =
        "GEMINI_API_KEY";

    public const int TimeoutSeconds = 60;

    public static string GenerateContentUrl =>
        $"{BaseUrl}/models/{Model}:generateContent";

    public static string ApiKey =>
        Environment.GetEnvironmentVariable(
            ApiKeyEnvironmentVariable
        ) ?? throw new InvalidOperationException(
            "Gemini API key is missing."
        );
}