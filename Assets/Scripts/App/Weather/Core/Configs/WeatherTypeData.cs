using UnityEngine;

namespace App.Weather.Config
{
    [CreateAssetMenu(fileName = "WeatherTypeData", menuName = "Weather/Weather Type Data")]
    public class WeatherTypeData : ScriptableObject
    {
        public string weatherType;
        public WeatherEffect weatherEffect;
    }
}