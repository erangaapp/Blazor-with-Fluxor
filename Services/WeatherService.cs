using blazor.fluxor.demo.Dto;

namespace blazor.fluxor.demo.Services;

public class WeatherService
{
    public async Task<WeatherForecastDto[]> GetForecastsAsync()
    {
        await Task.Delay(500);
        var start = DateOnly.FromDateTime(DateTime.Now);
        var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
        return Enumerable.Range(1, 5).Select(i => new WeatherForecastDto(
            start.AddDays(i),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)])).ToArray();
    }
}
