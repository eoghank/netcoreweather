namespace WeatherMvc.Models;

public sealed class WeatherViewModel
{
    public string? City { get; set; }
    public string Unit { get; set; } = "C";

    public WeatherResultDto? Weather { get; set; }
    public string? Error { get; set; }

    public bool UseFahrenheit =>
        string.Equals(Unit, "F", StringComparison.OrdinalIgnoreCase);

    public string UnitLabel => UseFahrenheit ? "°F" : "°C";

    public double Temp(double c) => UseFahrenheit ? (c * 9.0 / 5.0) + 32.0 : c;
}

public sealed record WeatherResultDto(
    string LocationLabel,
    double Latitude,
    double Longitude,
    string CurrentTimeIso,
    double CurrentTempC,
    double CurrentWindKph,
    double? TodayHighC,
    double? TodayLowC
);
