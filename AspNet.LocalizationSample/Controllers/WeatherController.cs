using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AspNet.LocalizationSample.Models;

namespace AspNet.LocalizationSample.Controllers;

/// <summary>
/// Weather controller demonstrating localization in REST API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IStringLocalizer<SharedResources> _localizer;
    private static readonly WeatherCondition[] Summaries = Enum.GetValues<WeatherCondition>();

    public WeatherController(IStringLocalizer<SharedResources> localizer)
    {
        _localizer = localizer;
    }

    /// <summary>
    /// Get weather forecast with localized response
    /// </summary>
    /// <param name="days">Number of days for forecast (default: 5)</param>
    /// <returns>Weather forecast with localized messages</returns>
    [HttpGet("forecast")]
    public ActionResult<WeatherResponseDto> GetWeatherForecast([FromQuery] int days = 5)
    {
        if (days < 1 || days > 10)
        {
            return BadRequest(new {
                Message = _localizer["BadRequest"].Value,
                Culture = System.Globalization.CultureInfo.CurrentCulture.Name
            });
        }

        var forecasts = Enumerable.Range(1, days).Select(index =>
        {
            var condition = Summaries[Random.Shared.Next(Summaries.Length)];
            var temperatureC = Random.Shared.Next(-20, 55);

            return new LocalizedWeatherForecastDto
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = temperatureC,
                TemperatureF = 32 + (int)(temperatureC / 0.5556),
                Summary = condition.ToString(),
                LocalizedSummary = _localizer[condition.ToString()].Value,
                DateLabel = _localizer["Date"].Value,
                TemperatureLabel = _localizer["Temperature"].Value,
                SummaryLabel = _localizer["Summary"].Value
            };
        }).ToArray();

        var response = new WeatherResponseDto
        {
            Forecasts = forecasts,
            Message = _localizer["WeatherForecast"].Value,
            CurrentCulture = System.Globalization.CultureInfo.CurrentCulture.Name
        };

        return Ok(response);
    }

    /// <summary>
    /// Get current weather with localized response
    /// </summary>
    /// <returns>Current weather with localized messages</returns>
    [HttpGet("current")]
    public ActionResult<LocalizedWeatherForecastDto> GetCurrentWeather()
    {
        var condition = Summaries[Random.Shared.Next(Summaries.Length)];
        var temperatureC = Random.Shared.Next(-20, 55);

        var weather = new LocalizedWeatherForecastDto
        {
            Date = DateOnly.FromDateTime(DateTime.Now),
            TemperatureC = temperatureC,
            TemperatureF = 32 + (int)(temperatureC / 0.5556),
            Summary = condition.ToString(),
            LocalizedSummary = _localizer[condition.ToString()].Value,
            DateLabel = _localizer["Date"].Value,
            TemperatureLabel = _localizer["Temperature"].Value,
            SummaryLabel = _localizer["Summary"].Value
        };

        return Ok(weather);
    }
}
