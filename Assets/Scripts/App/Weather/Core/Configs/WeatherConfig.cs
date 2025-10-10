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
                Debug.LogWarning($"WeatherConfig: weatherType is null or empty, returning default");
                return defaultEffect;
            }

            string searchType = weatherType.ToLower();
            Debug.Log($"WeatherConfig: Searching for weather type '{searchType}' in {weatherEffects.Count} effects");

            foreach (var effect in weatherEffects)
            {
                if (effect == null) continue;

                string effectAnimationName = effect.animationName?.ToLower() ?? "";
                Debug.Log($"WeatherConfig: Checking effect '{effect.name}' with animation '{effectAnimationName}' against '{searchType}'");

                if (effectAnimationName.Contains(searchType))
                {
                    Debug.Log($"WeatherConfig: Found match - {effect.name}");
                    return effect;
                }
            }

            Debug.LogWarning($"WeatherConfig: No match found for '{weatherType}', returning default");
            return defaultEffect;
        }
    }
}