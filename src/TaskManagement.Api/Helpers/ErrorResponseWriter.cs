using System.Text.Json;
using TaskManagement.Application.DTOs.Common;

namespace TaskManagement.Api.Helpers;

public static class ErrorResponseWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static Task WriteAsync(HttpResponse response, int statusCode, string message) =>
        WriteAsync(response, statusCode, message, errors: null);

    public static async Task WriteAsync(
        HttpResponse response,
        int statusCode,
        string message,
        IDictionary<string, string[]>? errors)
    {
        if (response.HasStarted)
        {
            return;
        }

        response.ContentType = "application/json";
        response.StatusCode = statusCode;

        var payload = new ErrorResponse
        {
            Success = false,
            Message = message,
            Errors = errors
        };

        await response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }
}
