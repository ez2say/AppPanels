using App.Contracts;
using App.Weather.Data;
using App.Weather.Services;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Weather.Core
{
    public class WeatherController : IInitializable, IDisposable, ITabController
    {
        private readonly IWeatherModel _weatherModel;
        private readonly WeatherView _weatherView;
        private readonly WeatherService _weatherService;

        private CancellationTokenSource _weatherRequestCts;
        private bool _isActiveTab;
        private float _timeSinceLastRequest;

        [Inject]
        public WeatherController(
            IWeatherModel weatherModel,
            WeatherView weatherView,
            WeatherService weatherService)
        {
            _weatherModel = weatherModel;
            _weatherView = weatherView;
            _weatherService = weatherService;
        }

        public void Initialize()
        {
            _weatherModel.OnWeatherChanged += UpdateView;
            UpdateView();
        }

        public void SetActive(bool active)
        {
            _isActiveTab = active;

            if (active)
            {
                _weatherView.Show();
                RequestWeatherUpdate();
            }
            else
            {
                _weatherView.Hide();
                CancelPendingRequests();
            }
        }

        public void Update()
        {
            if (!_isActiveTab) return;

            _timeSinceLastRequest += Time.deltaTime;

            if (_timeSinceLastRequest >= 5f)
            {
                RequestWeatherUpdate();
                _timeSinceLastRequest = 0f;
            }

        }

        private async void RequestWeatherUpdate()
        {
            CancelPendingRequests();
            _weatherRequestCts = new CancellationTokenSource();
                        UpdateView();
            try
            {
                var weatherPeriod = await _weatherService.GetWeatherAsync(_weatherRequestCts.Token);
                UpdateWeatherData(weatherPeriod);
            }
            catch (OperationCanceledException)
            {
                throw new Exception("WeatherController: Request cancelled");
            }
            catch (Exception ex)
            {
                _weatherModel.CurrentWeather = "Ошибка загрузки";
                _weatherModel.WeatherIcon = "?";
                throw new Exception($"WeatherController: Request failed - {ex.Message}");
            }
            UpdateView();
        }

        private void UpdateWeatherData(WeatherPeriod weatherPeriod)
        {
            _weatherModel.CurrentWeather = $"{weatherPeriod.Name} - {weatherPeriod.Temperature}{weatherPeriod.TemperatureUnit}";
            _weatherModel.WeatherIcon = GetWeatherIcon(weatherPeriod.Icon);
        }

        private void UpdateView()
        {
            _weatherView.UpdateWeatherDisplay(_weatherModel.CurrentWeather, _weatherModel.WeatherIcon);
        }

        private string GetWeatherIcon(string iconUrl)
        {
            if (string.IsNullOrEmpty(iconUrl))
            {
                return "default";
            }

            string iconUrlLower = iconUrl.ToLower();

            if (iconUrlLower.Contains("skc") || iconUrlLower.Contains("few") || iconUrlLower.Contains("sunny") || iconUrlLower.Contains("clear"))
                return "sunny";

            if (iconUrlLower.Contains("sct") || iconUrlLower.Contains("bkn") || iconUrlLower.Contains("cloud"))
                return "cloudy";

            if (iconUrlLower.Contains("ovc") || iconUrlLower.Contains("fog"))
                return "cloudy";

            if (iconUrlLower.Contains("rain") || iconUrlLower.Contains("shower"))
                return "rainy";

            if (iconUrlLower.Contains("snow") || iconUrlLower.Contains("cold"))
                return "snowy";

            if (iconUrlLower.Contains("tsra") || iconUrlLower.Contains("thunder"))
                return "rainy";

            if (iconUrlLower.Contains("wind"))
                return "cloudy";

            return "default";
        }

        private void CancelPendingRequests()
        {
            _weatherRequestCts?.Cancel();
            _weatherRequestCts?.Dispose();
            _weatherRequestCts = null;
        }

        public void Dispose()
        {
            _weatherModel.OnWeatherChanged -= UpdateView;
            CancelPendingRequests();
        }
    }
}