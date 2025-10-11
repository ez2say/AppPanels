using UnityEngine;
using Zenject;
using DG.Tweening;
using App.Contracts;
using System.Collections.Generic;

namespace App.Clicker
{
    public class ClickEffectsService : IClickerEffectService
    {
        private readonly ClickerConfig _config;
        private readonly AudioSource _audioSource;
        private readonly Transform _particleContainer;
        private readonly IGameObjectPool _particlePool;
        private readonly IGameObjectPool _coinImagePool;

        [Inject]
        public ClickEffectsService(
            ClickerConfig config,
            AudioSource audioSource,
            Transform particleContainer,
            IGameObjectPoolFactory poolFactory)
        {
            _config = config;
            _audioSource = audioSource;
            _particleContainer = particleContainer;

            _particlePool = poolFactory.Create(_config.ClickParticle.gameObject, _particleContainer, 10);

            _coinImagePool = poolFactory.Create(_config.CoinImage, _particleContainer, 5);
        }

        public void PlayClickEffects(Vector3 position, Transform buttonTransform = null)
        {
            PlaySound();
            PlayParticles(position);
            PlayFlyingCoin(position);
            if (buttonTransform != null)
                PlayButtonAnimation(buttonTransform);
        }

        private void PlaySound()
        {
            _audioSource.PlayOneShot(_config.CoinClickSound);
        }

        private void PlayParticles(Vector3 position)
        {
            var obj = _particlePool.Get();
            var particle = obj.GetComponent<ParticleSystem>();

            obj.transform.position = position;

            particle.Play(true);

            var duration = particle.main.duration;
            DOVirtual.DelayedCall(duration, () =>
            {
                particle.Stop();
                _particlePool.Return(obj);
            });
        }

        private void PlayFlyingCoin(Vector3 buttonPosition)
        {
            var coinImage = _coinImagePool.Get();
            var coinTransform = coinImage.transform as RectTransform;
            var canvasGroup = coinTransform.GetComponent<CanvasGroup>();

            var randomOffset = new Vector3(
                Random.Range(-50f, 50f),
                Random.Range(-50f, 50f),
                0f
            );

            coinTransform.position = buttonPosition + randomOffset;
            coinTransform.localScale = Vector3.one * 0.5f;
            canvasGroup.alpha = 1f;

            coinTransform.DOMoveY(buttonPosition.y + 200f, 1f);
            coinTransform.DOScale(0.3f, 1f);
            canvasGroup.DOFade(0f, 1f);

            DOVirtual.DelayedCall(2f, () =>
            {
                if (coinImage != null && coinImage.activeInHierarchy)
                {
                    canvasGroup.alpha = 1f;
                    coinTransform.localScale = Vector3.one * 0.5f;
                    _coinImagePool.Return(coinImage);
                }
            });
        }

        private void PlayButtonAnimation(Transform buttonTransform)
        {
            buttonTransform.DOScale(
                _config.ButtonScaleMultiplier,
                _config.ButtonScaleAnimationDuration
            ).SetLoops(2, LoopType.Yoyo);
        }
    }
}