using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Zenject;
using App.Weather.Config;
using App.Contracts;

namespace App.Weather.Core
{
    public class WeatherView : MonoBehaviour, IWeatherView
    {
        [SerializeField] private TextMeshProUGUI _weatherText;
        [SerializeField] private Image _weatherIconImage;
        private WeatherConfig _weatherConfig;
        private Tween _currentAnimation;

        [Inject]
        public void Construct(WeatherConfig weatherConfig)
        {
            _weatherConfig = weatherConfig;
        }

        public void UpdateWeatherDisplay(string weatherText, string weatherType)
        {
            _weatherText.text = weatherText;
            _currentAnimation?.Kill();

            var weatherEffect = _weatherConfig.GetWeatherEffect(weatherType);

            _weatherIconImage.sprite = weatherEffect.Icon;

            AnimateWeatherIcon(weatherType);
        }

        private void AnimateWeatherIcon(string weatherType)
        {
            _weatherIconImage.transform.localScale = Vector3.one;

            switch (weatherType)
            {
                case "sunny":
                    _currentAnimation = _weatherIconImage.transform.DOScale(1.2f, 1f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                    break;

                case "rainy":
                    _currentAnimation = _weatherIconImage.transform.DOShakePosition(1f, 2f)
                        .SetLoops(-1);
                    break;

                case "snowy":
                    _currentAnimation = _weatherIconImage.transform.DORotate(new Vector3(0, 0, 360), 3f, RotateMode.FastBeyond360)
                        .SetLoops(-1, LoopType.Restart)
                        .SetEase(Ease.Linear);
                    break;

                case "cloudy":
                    _currentAnimation = _weatherIconImage.transform.DOScale(1.1f, 2f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                    break;

                default:
                    _currentAnimation = _weatherIconImage.transform.DOScale(1.1f, 2f)
                        .SetLoops(-1, LoopType.Yoyo)
                        .SetEase(Ease.InOutSine);
                    break;
            }
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide()
        {
            _currentAnimation?.Kill();
            gameObject.SetActive(false);
        }
    }
}