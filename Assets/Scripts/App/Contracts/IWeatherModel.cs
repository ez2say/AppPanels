using System;

namespace App.Contracts
{
    public interface IWeatherModel
    {
        string CurrentWeather { get; set; }
        string WeatherIcon { get; set; }
        event Action OnWeatherChanged;
    }
}