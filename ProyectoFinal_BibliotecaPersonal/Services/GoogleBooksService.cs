
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ProyectoFinal_BibliotecaPersonal.Models;

namespace ProyectoFinal_BibliotecaPersonal.Services;

public class GoogleBooksService
{
    private const string BaseUrl =
        "https://www.googleapis.com/books/v1/volumes";

    // Pega aquí tu clave de Google Books API.
    private const string ApiKey = "AIzaSyAYA6tA75rwXLz4sf-lrSzawRcgdqeebsM";

    private static readonly TimeSpan MinimumRequestInterval =
        TimeSpan.FromMilliseconds(1200);

    private readonly HttpClient _httpClient;
    private readonly SemaphoreSlim _requestLock = new(1, 1);

    private DateTime _lastRequestUtc = DateTime.MinValue;

    public GoogleBooksService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<List<GoogleBook>> SearchBooksAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<GoogleBook>();

        string searchTerm = query.Trim();

        bool isIsbn = searchTerm.All(character =>
            char.IsDigit(character) || character == '-');

        if (isIsbn)
        {
            searchTerm = $"isbn:{searchTerm.Replace("-", string.Empty)}";
        }

        string encodedQuery = Uri.EscapeDataString(searchTerm);
        string requestUrl =
            $"{BaseUrl}?q={encodedQuery}&maxResults=20&printType=books";

        GoogleBooksResponse? result =
            await SendRequestAsync<GoogleBooksResponse>(requestUrl);

        return result?.Items ?? new List<GoogleBook>();
    }

    public async Task<GoogleBook?> GetBookDetailAsync(string volumeId)
    {
        if (string.IsNullOrWhiteSpace(volumeId))
            return null;

        string encodedId = Uri.EscapeDataString(volumeId);
        string requestUrl = $"{BaseUrl}/{encodedId}";

        return await SendRequestAsync<GoogleBook>(requestUrl);
    }

    private async Task<T?> SendRequestAsync<T>(string requestUrl)
    {
        if (string.IsNullOrWhiteSpace(ApiKey) ||
            ApiKey == "PEGA_AQUI_TU_API_KEY")
        {
            throw new InvalidOperationException(
                "Debes colocar tu clave de Google Books API en GoogleBooksService.cs.");
        }

        await _requestLock.WaitAsync();

        try
        {
            TimeSpan elapsed =
                DateTime.UtcNow - _lastRequestUtc;

            TimeSpan remaining =
                MinimumRequestInterval - elapsed;

            if (remaining > TimeSpan.Zero)
                await Task.Delay(remaining);

            string url =
                $"{requestUrl}&key={Uri.EscapeDataString(ApiKey)}";

            using HttpResponseMessage response =
                await _httpClient.GetAsync(url);

            _lastRequestUtc = DateTime.UtcNow;

            if (!response.IsSuccessStatusCode)
            {
                string apiMessage =
                    await ReadApiErrorMessageAsync(response);

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    throw new HttpRequestException(
                        "Google Books ha alcanzado el límite de solicitudes (429). " +
                        "Espera un momento antes de volver a buscar. " +
                        "Si el problema continúa, revisa la cuota de la API. " +
                        apiMessage);
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    throw new HttpRequestException(
                        "Google Books rechazó el acceso. Comprueba que Books API " +
                        "esté habilitada y que la clave tenga los permisos correctos. " +
                        apiMessage);
                }

                throw new HttpRequestException(
                    $"Error de Google Books ({(int)response.StatusCode}). " +
                    apiMessage);
            }

            return await response.Content.ReadFromJsonAsync<T>();
        }
        finally
        {
            _requestLock.Release();
        }
    }

    private static async Task<string> ReadApiErrorMessageAsync(
        HttpResponseMessage response)
    {
        try
        {
            string content =
                await response.Content.ReadAsStringAsync();

            using JsonDocument document =
                JsonDocument.Parse(content);

            if (document.RootElement.TryGetProperty(
                "error", out JsonElement errorElement))
            {
                if (errorElement.TryGetProperty(
                    "message", out JsonElement messageElement))
                {
                    return messageElement.GetString() ?? string.Empty;
                }
            }
        }
        catch (JsonException)
        {
            // La respuesta no contenía un mensaje JSON válido.
        }

        return response.ReasonPhrase ?? "No se recibió información adicional.";
    }
}
