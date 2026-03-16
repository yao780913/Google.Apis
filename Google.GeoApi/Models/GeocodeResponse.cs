using System.Text.Json.Serialization;

namespace Google.GeoApi.Models;

public class GeocodeResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("results")]
    public List<GeocodeResult> Results { get; set; } = [];
}

public class GeocodeResult
{
    [JsonPropertyName("formatted_address")]
    public string FormattedAddress { get; set; } = string.Empty;

    [JsonPropertyName("geometry")]
    public Geometry Geometry { get; set; } = new();
}

public class Geometry
{
    [JsonPropertyName("location")]
    public Location Location { get; set; } = new();
}

public class Location
{
    [JsonPropertyName("lat")]
    public double Lat { get; set; }

    [JsonPropertyName("lng")]
    public double Lng { get; set; }
}
