using System;
using System.Collections.Generic;
using Newtonsoft.Json;


namespace App.Weather.Data
{
    [Serializable]
    public class WeatherData
    {
        [JsonProperty("properties")]
        public WeatherProperties Properties { get; set; }
    }

    [Serializable]
    public class WeatherProperties
    {
        [JsonProperty("periods")]
        public List<WeatherPeriod> Periods { get; set; }
    }

    [Serializable]
    public class WeatherPeriod
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("temperature")]
        public int Temperature { get; set; }

        [JsonProperty("temperatureUnit")]
        public string TemperatureUnit { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }
    }
}