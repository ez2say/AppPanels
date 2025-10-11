using UnityEngine;
using System.Collections.Generic;

namespace App.Weather.Config
{
    [CreateAssetMenu(fileName = "WeatherConfig", menuName = "Weather/Weather Config")]
    public class WeatherConfig : ScriptableObject
    {
        [Header("Weather Effects")]
        public List<WeatherEffect> weatherEffects = new List<WeatherEffect>();
        public WeatherEffect defaultEffect;

        public WeatherEffect GetWeatherEffect(string weatherType)
        {
            if (string.IsNullOrEmpty(weatherType))
            {
                return defaultEffect;
            }

            string searchType = weatherType.ToLower();

            foreach (var effect in weatherEffects)
            {
                if (effect == null) continue;

                string effectAnimationName = effect.name?.ToLower() ?? "";

                if (effectAnimationName.Contains(searchType))
                {
                    return effect;
                }
            }

            return defaultEffect;
        }
    }
}