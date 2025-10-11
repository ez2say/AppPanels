using UnityEngine;

namespace App.Weather.Config
{
    [CreateAssetMenu(fileName = "WeatherEffect", menuName = "Weather/Weather Effect")]
    public class WeatherEffect : ScriptableObject
    {
        public string Name => _name;
        public Sprite Icon => _icon;


        [Header("Visuals")]
        [SerializeField] private Sprite _icon;

        [Header("Name")]
        [SerializeField] private string _name;



    }
}