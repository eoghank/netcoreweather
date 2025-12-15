using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WeatherMvc.Models;

namespace WeatherMvc.Services;

public sealed class OpenMeteoClient
{
    private readonly HttpClient _http;
    public OpenMeteoClient(HttpClient http) => _http = http;

    public async Task<WeatherResultDto> GetWeatherByCityAsync(string city, CancellationToken ct = default)
    {
        city = (city ?? "").Trim();
        if (city.Length < 2) throw new ArgumentException("Enter a city name (at least 2 characters).");

        var geo = await GeocodeAsync(city, ct);
        if (geo is null) throw new InvalidOperationException($"No match found for '{city}'.");

        return await ForecastAsync(geo, ct);
    }

    private async Task<GeoResult?> GeocodeAsync(string city, CancellationToken ct)
    {
        var url =
            "https://geocoding-api.open-meteo.com/v1/search" +
            $"?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";

        var resp = await _http.GetFromJsonAsync<GeocodingResponse>(url, ct);
        var first = resp?.Results?.FirstOrDefault();
        if (first is null) return null;

        return new GeoResult(first.Name, first.Country, first.Latitude, first.Longitude);
    }

    private async Task<WeatherResultDto> ForecastAsync(GeoResult geo, CancellationToken ct)
    {
        var url =
            "https://api.open-meteo.com/v1/forecast" +
            $"?latitude={geo.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            $"&longitude={geo.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
            "&current=temperature_2m,wind_speed_10m" +
            "&daily=temperature_2m_max,temperature_2m_min" +
            "&forecast_days=1" +
            "&timezone=auto";

        var resp = await _http.GetFromJsonAsync<ForecastResponse>(url, ct)
                   ?? throw new InvalidOperationException("Weather API returned no data.");

        var hi = resp.Daily?.TemperatureMax?.FirstOrDefault();
        var lo = resp.Daily?.TemperatureMin?.FirstOrDefault();

        return new WeatherResultDto(
            LocationLabel: $"{geo.Name}, {geo.Country}",
            Latitude: geo.Latitude,
            Longitude: geo.Longitude,
            CurrentTimeIso: resp.Current?.Time ?? "",
            CurrentTempC: resp.Current?.TemperatureC ?? double.NaN,
            CurrentWindKph: resp.Current?.WindKph ?? double.NaN,
            TodayHighC: hi,
            TodayLowC: lo
        );
    }

    private sealed record GeoResult(string Name, string Country, double Latitude, double Longitude);

    private sealed class GeocodingResponse
    {
        [JsonPropertyName("results")]
        public List<GeocodingItem>? Results { get; set; }
    }

    private sealed class GeocodingItem
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("country")] public string Country { get; set; } = "";
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
    }

    private sealed class ForecastResponse
    {
        [JsonPropertyName("current")]
        public CurrentBlock? Current { get; set; }

        [JsonPropertyName("daily")]
        public DailyBlock? Daily { get; set; }
    }

    private sealed class CurrentBlock
    {
        [JsonPropertyName("time")] public string? Time { get; set; }
        [JsonPropertyName("temperature_2m")] public double? TemperatureC { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double? WindKph { get; set; }
    }

    private sealed class DailyBlock
    {
        [JsonPropertyName("temperature_2m_max")] public List<double>? TemperatureMax { get; set; }
        [JsonPropertyName("temperature_2m_min")] public List<double>? TemperatureMin { get; set; }
    }
}
