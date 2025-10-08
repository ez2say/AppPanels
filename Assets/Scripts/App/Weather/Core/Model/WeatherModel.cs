using App.Contracts;
using System;

namespace App.Weather.Models
{
    [Serializable]
    public class WeatherModel:IWeatherModel
    {
        private string _currentWeather = "Загрузка...";
        private string _weatherIcon = "иконка";

        public string CurrentWeather
        {
            get => _currentWeather;
            set
            {
                if (_currentWeather != value)
                {
                    _currentWeather = value;
                    OnWeatherChanged?.Invoke();
                }
            }
        }

        public string WeatherIcon
        {
            get => _weatherIcon;
            set
            {
                if (_weatherIcon != value)
                {
                    _weatherIcon = value;
                    OnWeatherChanged?.Invoke();
                }
            }
        }

        public event Action OnWeatherChanged;
    }
}