using System.Net.Http.Json;
using System.Text.Json;
using PruebaMud.Models;

namespace PruebaMud.Services;

public class LocalApiService
{
    private readonly HttpClient _http;
    private readonly string? _url;
    private readonly string? _apiKey;

    public LocalApiService(
        HttpClient http,
        IConfiguration config)
    {
        _http = http;

        _url = config["LocalApi:Url"];
        _apiKey = config["LocalApi:ApiKey"];
    }

    public async Task<(bool Ok, string? Error, string? Json)>
        EnviarCurvasAsync(
            PatientAssaysFile datos,
            CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_url))
            return (false, "Falta configurar LocalApi:Url.", null);

        if (string.IsNullOrWhiteSpace(_apiKey))
            return (false, "Falta configurar LocalApi:ApiKey.", null);

        try
        {
            using var peticion = new HttpRequestMessage(
                HttpMethod.Post, _url);

            // Autenticación mediante API Key
            peticion.Headers.Add("X-Api-Key", _apiKey);

            // Enviamos el PatientAssaysFile completo
            peticion.Content = JsonContent.Create(datos);

            using var respuesta =
                await _http.SendAsync(peticion, ct);

            var cuerpo =
                await respuesta.Content.ReadAsStringAsync(ct);

Console.WriteLine("RESPUESTA API:");
Console.WriteLine(cuerpo);

            if (!respuesta.IsSuccessStatusCode)
            {
                return (
                    false,
                    $"La API respondió {(int)respuesta.StatusCode}: {Recortar(cuerpo)}",
                    null
                );
            }

            if (string.IsNullOrWhiteSpace(cuerpo))
                return (false, "La API respondió sin contenido.", null);

            using var documento = JsonDocument.Parse(cuerpo);

            return (true, null, cuerpo);
        }
        catch (JsonException ex)
        {
            return (false, $"Respuesta JSON no válida: {ex.Message}", null);
        }
        catch (HttpRequestException ex)
        {
            return (false, $"Error de conexión: {ex.Message}", null);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return (false, "La API tardó demasiado en responder.", null);
        }
    }

    private static string Recortar(string texto) =>
        texto.Length <= 300
            ? texto
            : texto[..300] + "…";
}