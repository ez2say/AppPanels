using System;
using App.Contracts;
using UnityEngine;

namespace App.Clicker.Core
{
    [Serializable]
    public class ClickerModel : IClickerModel
    {
        public event Action OnDataChanged;
        public int Coins => _coins;
        public int Energy => _energy;
        public float EnergyCooldown => _energyCooldown;

        private readonly int _maxEnergy;
        private readonly float _energyRechargeTime;
        private readonly int _energyRechargeAmount;
        private readonly int _coinsPerClick;

        private int _coins;
        private int _energy;
        private float _energyCooldown;

        public ClickerModel(ClickerConfig config)
        {
            _maxEnergy = config.MaxEnergy;
            _energyRechargeTime = config.EnergyRechargeTime;
            _energyRechargeAmount = config.EnergyRechargeAmount;
            _energy = _maxEnergy;
            _coinsPerClick = config.CoinsPerClick;
        }

        public void AddCoin()
        {
            if (TrySpendEnergy())
            {
                _coins += _coinsPerClick;
                OnDataChanged?.Invoke();
            }
            else
            {
                throw new Exception("ClickerModel: Cannot add coin - no energy!");
            }
        }

        public bool TrySpendEnergy()
        {
            if (_energy >= _coinsPerClick)
            {
                _energy -= _coinsPerClick;
                OnDataChanged?.Invoke();
                return true;
            }

            return false;
        }

        public void UpdateEnergy(float deltaTime)
        {
            if (_energy >= _maxEnergy) return;

            _energyCooldown += deltaTime;

            if (_energyCooldown >= _energyRechargeTime)
            {
                _energy = Math.Min(_energy + _energyRechargeAmount, _maxEnergy);
                _energyCooldown = 0f;
                OnDataChanged?.Invoke();
            }
            else
            {
                OnDataChanged?.Invoke();
            }
        }
    }
}