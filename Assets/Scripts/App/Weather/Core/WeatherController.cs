using App.Contracts;
using App.Weather.Config;
using App.Weather.Data;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Weather.Core
{
    public class WeatherController : IInitializable, IDisposable, ITabController, ITickable
    {
        private readonly IWeatherModel _weatherModel;
        private readonly IWeatherView _weatherView;
        private readonly IWeatherService _weatherService;
        private readonly WeatherConfig _weatherConfig;

        private CancellationTokenSource _weatherRequestCts;
        private bool _isActiveTab;
        private float _timeSinceLastRequest;

        [Inject]
        public WeatherController(
            IWeatherModel weatherModel,
            IWeatherView weatherView,
            IWeatherService weatherService,
            WeatherConfig weatherConfig)
        {
            _weatherModel = weatherModel;
            _weatherView = weatherView;
            _weatherService = weatherService;
            _weatherConfig = weatherConfig;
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

        public void Tick()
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
                throw new Exception($"WeatherController: Request failed - {ex.Message}");
            }

            UpdateView();
        }

        private void UpdateWeatherData(WeatherPeriod weatherPeriod)
        {
            _weatherModel.CurrentWeather =
                $"{weatherPeriod.Name} - {weatherPeriod.Temperature}{weatherPeriod.TemperatureUnit}";
            _weatherModel.WeatherIcon = GetWeatherIconFromConfig(weatherPeriod.Icon);
        }

        private void UpdateView()
        {
            _weatherView.UpdateWeatherDisplay(_weatherModel.CurrentWeather, _weatherModel.WeatherIcon);
        }

        private void CancelPendingRequests()
        {
            _weatherRequestCts?.Cancel();
            _weatherRequestCts?.Dispose();
            _weatherRequestCts = null;
        }

        private string GetWeatherIconFromConfig(string iconUrl)
        {
            if (string.IsNullOrEmpty(iconUrl))
                return _weatherConfig.defaultEffect?.name ?? "default";

            var effect = _weatherConfig.GetWeatherEffect(iconUrl);
            return effect?.name ?? _weatherConfig.defaultEffect?.name ?? "default";
        }

        public void Dispose()
        {
            _weatherModel.OnWeatherChanged -= UpdateView;
            CancelPendingRequests();
        }
    }
}
