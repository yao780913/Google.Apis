using Microsoft.Extensions.Configuration;
using Google.GeoApi.Services;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var apiKey = configuration["GoogleApi:Key"]
    ?? throw new InvalidOperationException("請先設定 User Secret: dotnet user-secrets set \"GoogleApi:Key\" \"你的API_KEY\"");

using var httpClient = new HttpClient();
var service = new GeocodingService(httpClient, apiKey);

Console.Write("請輸入地址: ");
var address = Console.ReadLine();

if (string.IsNullOrWhiteSpace(address))
{
    Console.WriteLine("地址不可為空");
    return;
}

var result = await service.GetGeocodeAsync(address);

if (result is null || result.Status != "OK" || result.Results.Count == 0)
{
    Console.WriteLine($"查詢失敗，狀態: {result?.Status ?? "無回應"}");
    return;
}

var location = result.Results[0].Geometry.Location;
Console.WriteLine($"地址: {result.Results[0].FormattedAddress}");
Console.WriteLine($"緯度: {location.Lat}");
Console.WriteLine($"經度: {location.Lng}");
