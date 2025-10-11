using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using App.Contracts;

namespace App.Clicker.Core
{
    public class ClickerView : MonoBehaviour, IClickerView
    {
        public Button CoinButton => _coinButton;
        public AudioSource AudioSource => _audioSource;
        public Transform ParticleContainer => _particleContainer;
        public Vector3 CoinButtonPosition => _coinButton.transform.position;

        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI _coinsText;
        [SerializeField] private TextMeshProUGUI _energyText;
        [SerializeField] private TextMeshProUGUI _cooldownText;
        [SerializeField] private Slider _energySlider;
        [SerializeField] private Button _coinButton;
        [SerializeField] private Image _sliderFillImage;
        [SerializeField] private Image _sliderBackgroundImage;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private Transform _particleContainer;

        [Inject] private ClickerConfig _clickerConfig;

        private void Start()
        {
            ApplyConfigStyles();
        }

        private void ApplyConfigStyles()
        {
            _energyText.color = _clickerConfig.EnergyColor;
            _sliderFillImage.color = _clickerConfig.SliderFillColor;
            _sliderBackgroundImage.color = _clickerConfig.SliderBackgroundColor;
        }

        public void UpdateDisplay(int coins, int energy, float cooldown)
        {
            _coinsText.text = $"Coins: {coins}";
            _energyText.text = $"Energy: {energy}/{_clickerConfig.MaxEnergy}";
            _energySlider.value = (float)energy / _clickerConfig.MaxEnergy;
            _cooldownText.text = $"Next energy in: {cooldown:F1}s";
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}