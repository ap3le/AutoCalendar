using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Maui.Storage;
using AutoCalendar.Configuration;

namespace AutoCalendar.Services.AI;

public class GeminiService : IAIService
{
    private readonly HttpClient _httpClient;

    public GeminiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<T> GenerateStructuredAsync<T>(
        string prompt,
        object schema,
        CancellationToken cancellationToken = default)
        where T : class
    {
        // string? apiKey = await SecureStorage.Default.GetAsync(
        //     AIConstants.ApiKeyStorageName
        // );
        string apiKey = AIConstants.ApiKey;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Gemini API key is missing."
            );
        }

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",

                    parts = new[]
                    {
                        new
                        {
                            text = prompt
                        }
                    }
                }
            },

            generationConfig = new
            {
                responseMimeType = "application/json",

                responseJsonSchema = schema
            }
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            AIConstants.GenerateContentUrl
        );

        request.Headers.Add(
            "x-goog-api-key",
            apiKey
        );

        request.Content = JsonContent.Create(requestBody);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content
            .ReadAsStringAsync(cancellationToken);

        string json = ExtractJson(responseBody);

        T? result = JsonSerializer.Deserialize<T>(json);

        if (result == null)
        {
            throw new InvalidOperationException(
                "Gemini returned an invalid response."
            );
        }

        return result;
    }

    private static string ExtractJson(string responseBody)
    {
        using var document = JsonDocument.Parse(responseBody);

        var root = document.RootElement;

        if (!root.TryGetProperty("candidates", out var candidates)
            || candidates.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "Gemini returned no candidates."
            );
        }

        var candidate = candidates[0];

        if (candidate.TryGetProperty("finishReason", out var reason)
            && reason.GetString() != "STOP")
        {
            throw new InvalidOperationException(
                $"Gemini response ended with: {reason.GetString()}"
            );
        }

        if (!candidate.TryGetProperty("content", out var content)
            || !content.TryGetProperty("parts", out var parts))
        {
            throw new InvalidOperationException(
                "Gemini returned no content."
            );
        }

        var builder = new StringBuilder();

        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("thought", out var thought)
                && thought.ValueKind == JsonValueKind.True)
            {
                continue;
            }

            if (part.TryGetProperty("text", out var text))
            {
                builder.Append(text.GetString());
            }
        }

        string result = builder.ToString();

        if (string.IsNullOrWhiteSpace(result))
        {
            throw new InvalidOperationException(
                "Gemini returned empty content."
            );
        }

        return result;
    }
}