using System.Text.Json;
using Google.GeoApi.Models;

namespace Google.GeoApi.Services;

public class GeocodingService
{
    private const string BaseUrl = "https://maps.googleapis.com/maps/api/geocode/json";
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeocodingService(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
    }

    public async Task<GeocodeResponse?> GetGeocodeAsync(string address)
    {
        var encodedAddress = Uri.EscapeDataString(address);
        var url = $"{BaseUrl}?address={encodedAddress}&key={_apiKey}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<GeocodeResponse>(json);
    }
}
