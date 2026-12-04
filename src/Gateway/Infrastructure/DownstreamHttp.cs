using System.Text.Json;
using Gateway.Application;

namespace Gateway.Infrastructure;

public static class DownstreamHttp
{
    public static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> call, string service)
    {
        HttpResponseMessage response;

        try
        {
            response = await call();
        }
        catch (HttpRequestException)
        {
            throw new ServiceException(StatusCodes.Status503ServiceUnavailable, service, $"{service} недоступен");
        }

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        int status = (int)response.StatusCode;
        string message = await ReadErrorAsync(response);

        throw new ServiceException(status, service, message);
    }

    public static async Task<T> ReadAsync<T>(HttpResponseMessage response, string service)
    {
        string text = await response.Content.ReadAsStringAsync();
        var value = JsonSerializer.Deserialize<T>(text, Options);

        if (value == null)
        {
            throw new ServiceException(StatusCodes.Status502BadGateway, service, $"{service} вернул пустой ответ");
        }

        return value;
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        string text = await response.Content.ReadAsStringAsync();

        try
        {
            using var doc = JsonDocument.Parse(text);

            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("error", out var error))
            {
                return error.GetString() ?? text;
            }
        }
        catch (JsonException)
        {
        }

        return string.IsNullOrWhiteSpace(text) ? response.ReasonPhrase ?? "неизвестная ошибка" : text;
    }
}
