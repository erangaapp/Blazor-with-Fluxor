using blazor.fluxor.demo.Dto;

namespace blazor.fluxor.demo.Store.Weather;

public record LoadWeatherAction;
public record SetForecastsAction(WeatherForecastDto[] Forecasts);
