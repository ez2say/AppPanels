using UnityEngine;

namespace App.Weather.Config
{
    [CreateAssetMenu(fileName = "WeatherEffect", menuName = "Weather/Weather Effect")]
    public class WeatherEffect : ScriptableObject
    {
        [Header("Visuals")]
        public Sprite icon;
        public ParticleSystem particleEffectPrefab;

        [Header("Audio")]
        public AudioClip backgroundSound;

        [Header("Animation")]
        public string animationName;

    }
}