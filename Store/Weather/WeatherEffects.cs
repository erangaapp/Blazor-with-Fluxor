using blazor.fluxor.demo.Services;
using blazor.fluxor.demo.Store.UI;
using Fluxor;

namespace blazor.fluxor.demo.Store.Weather;

public class WeatherEffects
{
    private readonly WeatherService _service = new();

    [EffectMethod]
    public async Task HandleLoadWeather(
        LoadWeatherAction action, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LoadingStartedAction());
        try
        {
            var forecasts = await _service.GetForecastsAsync();
            dispatcher.Dispatch(new SetForecastsAction(forecasts));
        }
        finally
        {
            dispatcher.Dispatch(new LoadingEndedAction());
        }
    }
}
