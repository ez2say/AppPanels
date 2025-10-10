using UnityEngine;

namespace App.Clicker
{
    [CreateAssetMenu(fileName = "ClickerConfig", menuName = "Clicker/Clicker Config")]
    public class ClickerConfig : ScriptableObject
    {
        [Header("Colors")]
        [SerializeField] private Color _energyColor = Color.blue;
        [SerializeField] private Color _sliderFillColor = Color.green;
        [SerializeField] private Color _sliderBackgroundColor = Color.gray;

        [Header("Audio")]
        [SerializeField] private AudioClip _coinClickSound;

        [Header("Visual Effects")]
        [SerializeField] private ParticleSystem _clickParticle;
        [SerializeField] private float _buttonScaleAnimationDuration = 0.1f;
        [SerializeField] private float _buttonScaleMultiplier = 0.9f;

        public Color EnergyColor => _energyColor;
        public Color SliderFillColor => _sliderFillColor;
        public Color SliderBackgroundColor => _sliderBackgroundColor;
        public AudioClip CoinClickSound => _coinClickSound;
        public ParticleSystem ClickParticle => _clickParticle;
        public float ButtonScaleAnimationDuration => _buttonScaleAnimationDuration;
        public float ButtonScaleMultiplier => _buttonScaleMultiplier;
    }
}