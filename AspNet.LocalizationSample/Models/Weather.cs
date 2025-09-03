namespace AspNet.LocalizationSample.Models;

/// <summary>
/// Weather forecast model for demonstration of localization
/// </summary>
public class WeatherForecast
{
    public DateOnly Date { get; set; }
    public int TemperatureC { get; set; }
    public string Summary { get; set; } = string.Empty;
    
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

/// <summary>
/// Localized weather forecast response DTO
/// </summary>
public class LocalizedWeatherForecastDto
{
    public DateOnly Date { get; set; }
    public int TemperatureC { get; set; }
    public int TemperatureF { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string LocalizedSummary { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public string TemperatureLabel { get; set; } = string.Empty;
    public string SummaryLabel { get; set; } = string.Empty;
}

/// <summary>
/// Weather conditions enum for localization demonstration
/// </summary>
public enum WeatherCondition
{
    Freezing,
    Bracing,
    Chilly,
    Cool,
    Mild,
    Warm,
    Balmy,
    Hot,
    Sweltering,
    Scorching
}

/// <summary>
/// Response DTO for weather API with localized messages
/// </summary>
public class WeatherResponseDto
{
    public IEnumerable<LocalizedWeatherForecastDto> Forecasts { get; set; } = new List<LocalizedWeatherForecastDto>();
    public string Message { get; set; } = string.Empty;
    public string CurrentCulture { get; set; } = string.Empty;
}
