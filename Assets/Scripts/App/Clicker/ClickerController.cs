using App.Clicker;
using App.Contracts;
using System;
using UnityEngine;
using Zenject;

namespace App.Clicker.Core
{
    public class ClickerController : IInitializable, IDisposable, ITickable, ITabController
    {
        private const float AUTO_CLICK_INTERVAL = 3f;

        private readonly IClickerModel _clickerModel;
        private readonly ClickerView _clickerView;

        private float _autoClickTimer;
        private bool _isActiveTab;

        [Inject]
        public ClickerController(
        IClickerModel clickerModel,
        ClickerView clickerView)
        {
            _clickerModel = clickerModel;
            _clickerView = clickerView;
        }

        public void Initialize()
        {
            _clickerModel.OnDataChanged += UpdateView;
            _clickerView.CoinButton.onClick.AddListener(OnCoinClick);
            UpdateView();
        }

        public void SetActive(bool active)
        {
            _isActiveTab = active;
            _clickerView.gameObject.SetActive(active);
        }

        public void Tick()
        {
            if (!_isActiveTab) return;

            _clickerModel.UpdateEnergy(Time.deltaTime);

            _autoClickTimer += Time.deltaTime;
            if (_autoClickTimer >= AUTO_CLICK_INTERVAL)
            {
                _clickerView.CoinButton.onClick.Invoke();
                _autoClickTimer = 0f;
            }

            UpdateView();
        }

        private void OnCoinClick()
        {
            _clickerModel.AddCoin();
            _clickerView.PlayCoinClickEffects();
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