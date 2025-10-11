using App.Clicker;
using App.Contracts;
using System;
using UnityEngine;
using Zenject;

namespace App.Clicker.Core
{
    public class ClickerController : IInitializable, IDisposable, ITickable, ITabController
    {
        private readonly IClickerModel _clickerModel;
        private readonly IClickerView _clickerView;
        private readonly IClickerEffectService _effectsService;
        private readonly float _autoClickInterval;

        private float _autoClickTimer;
        private bool _isActiveTab;

        [Inject]
        public ClickerController(
            IClickerModel clickerModel,
            IClickerView clickerView,
            IClickerEffectService effectsService,
            ClickerConfig config)
        {
            _clickerModel = clickerModel;
            _clickerView = clickerView;
            _effectsService = effectsService;
            _autoClickInterval = config.AutoClickInterval;
        }

        public void Initialize()
        {
            _clickerModel.OnDataChanged += UpdateView;
            _clickerView.CoinButton.onClick.AddListener(OnCoinClick);
        }

        public void SetActive(bool active)
        {
            _isActiveTab = active;
            if (active)
            {
                _clickerView.Show();
            }
            else
            {
                _clickerView.Hide();
            }
            UpdateView();
        }

        public void Tick()
        {
            if (!_isActiveTab) return;

            _clickerModel.UpdateEnergy(Time.deltaTime);

            _autoClickTimer += Time.deltaTime;
            if (_autoClickTimer >= _autoClickInterval)
            {
                OnCoinClick();
                _autoClickTimer = 0f;
            }
            UpdateView();
        }

        private void OnCoinClick()
        {
            try
            {
                _clickerModel.AddCoin();
                _effectsService.PlayClickEffects(
                    _clickerView.CoinButtonPosition,
                    _clickerView.CoinButton.transform
                );
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        private void UpdateView()
        {
            _clickerView.UpdateDisplay(
                _clickerModel.Coins,
                _clickerModel.Energy,
                _clickerModel.EnergyCooldown
            );
        }

        public void Dispose()
        {
            _clickerModel.OnDataChanged -= UpdateView;
            _clickerView.CoinButton.onClick.RemoveAllListeners();
        }
    }
}