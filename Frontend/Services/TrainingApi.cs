using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace Frontend.Services;

public class TrainingApi
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    private readonly JsonSerializerOptions _options =
        new(JsonSerializerDefaults.Web);

    public TrainingApi(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;

        _options.Converters.Add(new JsonStringEnumConverter());
    }

    private async Task<HttpRequestMessage> CreateRequest(
        HttpMethod method, string endpoint)
    {
        var token = await _js.InvokeAsync<string?>(
            "localStorage.getItem", "token");

        if (string.IsNullOrEmpty(token))
        {
            throw new Exception("Please log in first.");
        }

        var request = new HttpRequestMessage(method, endpoint);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return request;
    }

    public async Task<List<T>> GetAllAsync<T>(string endpoint)
    {
        using var request =
            await CreateRequest(HttpMethod.Get, endpoint);

        using var response = await _http.SendAsync(request);

        await CheckResponse(response);

        return await response.Content
                   .ReadFromJsonAsync<List<T>>(_options)
               ?? new List<T>();
    }

    public async Task SaveAsync<T>(
        string endpoint, T item, bool isEditing)
    {
        var method = isEditing
            ? HttpMethod.Put
            : HttpMethod.Post;

        using var request = await CreateRequest(method, endpoint);

        request.Content = JsonContent.Create(
            item, options: _options);

        using var response = await _http.SendAsync(request);

        await CheckResponse(response);
    }

    public async Task DeleteAsync(string endpoint)
    {
        using var request =
            await CreateRequest(HttpMethod.Delete, endpoint);

        using var response = await _http.SendAsync(request);

        await CheckResponse(response);
    }

    private static async Task CheckResponse(
        HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var message =
                await response.Content.ReadAsStringAsync();

            throw new Exception(
                string.IsNullOrWhiteSpace(message)
                    ? $"Request failed: {response.StatusCode}"
                    : message);
        }
    }

    public async Task<int> GetCurrentUserIdAsync()
    {
        var token = await _js.InvokeAsync<string?>(
            "localStorage.getItem", "token");

        if (string.IsNullOrEmpty(token))
        {
            throw new Exception("Please log in first.");
        }

        var payload = token.Split('.')[1]
            .Replace('-', '+')
            .Replace('_', '/');

        payload = payload.PadRight(
            (payload.Length + 3) / 4 * 4, '=');

        var bytes = Convert.FromBase64String(payload);

        using var json = JsonDocument.Parse(bytes);

        return int.Parse(
            json.RootElement.GetProperty("UserId").ToString());
    }
}