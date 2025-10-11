using System;
using System.Threading;
using System.Threading.Tasks;
using App.Contracts;
using App.RQ;
using App.Weather.Data;
using Newtonsoft.Json;
using UnityEngine.Networking;

namespace App.Weather.Services
{
    public class WeatherService:IWeatherService
    {
        private readonly RequestQueue _requestQueue;
        private const string WEATHER_API_URL = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";

        public WeatherService(RequestQueue requestQueue)
        {
            _requestQueue = requestQueue;
        }

        public async Task<WeatherPeriod> GetWeatherAsync(CancellationToken cancellationToken = default)
        {
            var request = new WeatherRequest();
            return await _requestQueue.EnqueueRequestAsync(request, cancellationToken);
        }

        private class WeatherRequest : IRequest<WeatherPeriod>
        {
            public async Task<WeatherPeriod> ExecuteAsync(CancellationToken cancellationToken = default)
            {
                using var webRequest = UnityWebRequest.Get(WEATHER_API_URL);
                webRequest.SetRequestHeader("User-Agent", "UnityWeatherApp");

                var operation = webRequest.SendWebRequest();

                while (!operation.isDone && !cancellationToken.IsCancellationRequested)
                {
                    await Task.Yield();
                }

                if (cancellationToken.IsCancellationRequested)
                {
                    webRequest.Abort();
                    throw new OperationCanceledException(cancellationToken);
                }

                if (webRequest.result != UnityWebRequest.Result.Success)
                {
                    throw new Exception($"Weather request failed: {webRequest.error}");
                }

                var jsonResponse = webRequest.downloadHandler.text;
                var weatherData = JsonConvert.DeserializeObject<WeatherData>(jsonResponse);

                return weatherData?.Properties?.Periods?[0]
                    ?? throw new Exception("No weather data available");
            }
        }
    }
}