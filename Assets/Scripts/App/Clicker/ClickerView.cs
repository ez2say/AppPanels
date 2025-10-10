using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Zenject;
using DG.Tweening;

namespace App.Clicker.Core
{
    public class ClickerView : MonoBehaviour
    {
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
        private ParticleSystem _currentParticles;

        public Button CoinButton => _coinButton;

        private void Start()
        {
            ApplyConfigStyles();
        }

        private void ApplyConfigStyles()
        {
            _energyText.color = _clickerConfig.EnergyColor;
            _sliderFillImage.color = _clickerConfig.SliderFillColor;
            _sliderBackgroundImage.color = _clickerConfig.SliderBackgroundColor;
            _audioSource.clip = _clickerConfig.CoinClickSound;
        }

        public void UpdateDisplay(int coins, int energy, float cooldown)
        {
            _coinsText.text = $"Coins: {coins}";
            _energyText.text = $"Energy: {energy}/1000";
            _energySlider.value = (float)energy / 1000f;
            _cooldownText.text = $"Next energy in: {cooldown:F1}s";
        }

        public void PlayCoinClickEffects()
        { 
            _audioSource.PlayOneShot(_clickerConfig.CoinClickSound);
            _currentParticles = Instantiate(_clickerConfig.ClickParticle, _particleContainer);
            _currentParticles.transform.position = _coinButton.transform.position;
            _currentParticles.Play();

            Destroy(_currentParticles.gameObject, _currentParticles.main.duration);

            PlayButtonAnimation();
        }

        private void PlayButtonAnimation()
        {
            var scaleTween = _coinButton.transform.DOScale(
                _clickerConfig.ButtonScaleMultiplier,
                _clickerConfig.ButtonScaleAnimationDuration
            ).SetLoops(2, LoopType.Yoyo);
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide()
        {
            if (_currentParticles != null)
            {
                Destroy(_currentParticles.gameObject);
            }
            gameObject.SetActive(false);
        }
    }
}