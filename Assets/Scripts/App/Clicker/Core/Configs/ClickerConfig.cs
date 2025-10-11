using UnityEngine;

namespace App.Clicker
{
    [CreateAssetMenu(fileName = "ClickerConfig", menuName = "Clicker/Clicker Config")]
    public class ClickerConfig : ScriptableObject
    {
        public Color EnergyColor => _energyColor;
        public Color SliderFillColor => _sliderFillColor;
        public Color SliderBackgroundColor => _sliderBackgroundColor;
        public AudioClip CoinClickSound => _coinClickSound;
        public ParticleSystem ClickParticle => _clickParticle;
        public float ButtonScaleAnimationDuration => _buttonScaleAnimationDuration;
        public float ButtonScaleMultiplier => _buttonScaleMultiplier;
        public GameObject CoinImage => _coinImage;
        public int MaxEnergy => _maxEnergy;
        public float EnergyRechargeTime => _energyRechargeTime;
        public int EnergyRechargeAmount => _energyRechargeAmount;
        public float AutoClickInterval => _autoClickInterval;
        public int CoinsPerClick => _coinsPerClick;

        [Header("Game Balance")]
        [SerializeField] private int _maxEnergy = 1000;
        [SerializeField] private float _energyRechargeTime = 10f;
        [SerializeField] private int _energyRechargeAmount = 10;
        [SerializeField] private float _autoClickInterval = 3f;
        [SerializeField] private int _coinsPerClick = 1;

        [Header("Colors")]
        [SerializeField] private Color _energyColor = Color.blue;
        [SerializeField] private Color _sliderFillColor = Color.green;
        [SerializeField] private Color _sliderBackgroundColor = Color.gray;

        [Header("Audio")]
        [SerializeField] private AudioClip _coinClickSound;

        [Header("Visual Effects")]
        [SerializeField] private GameObject _coinImage;
        [SerializeField] private ParticleSystem _clickParticle;
        [SerializeField] private float _buttonScaleAnimationDuration = 0.1f;
        [SerializeField] private float _buttonScaleMultiplier = 0.9f;
    }
}