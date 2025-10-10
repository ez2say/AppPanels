using System;
using App.Contracts;
using UnityEngine;

namespace App.Clicker.Core
{
    [Serializable]
    public class ClickerModel : IClickerModel
    {
        private int _coins;
        private int _energy = 1000;
        private float _energyCooldown;

        private const int MAX_ENERGY = 1000;
        private const float ENERGY_RECHARGE_TIME = 10f;
        private const int ENERGY_RECHARGE_AMOUNT = 10;

        public int Coins => _coins;
        public int Energy => _energy;
        public float EnergyCooldown => _energyCooldown;

        public event Action OnDataChanged;

        public void AddCoin()
        {

            if (TrySpendEnergy())
            {
                _coins++;
                OnDataChanged?.Invoke();
            }
            else
            {
                throw new Exception("ClickerModel: Cannot add coin - no energy!");
            }
        }

        public bool TrySpendEnergy()
        {
            if (_energy > 0)
            {
                _energy--;
                OnDataChanged?.Invoke();
                return true;
            }

            return false;
        }

        public void UpdateEnergy(float deltaTime)
        {
            if (_energy >= MAX_ENERGY) return;

            _energyCooldown += deltaTime;

            if (_energyCooldown >= ENERGY_RECHARGE_TIME)
            {
                _energy = Math.Min(_energy + ENERGY_RECHARGE_AMOUNT, MAX_ENERGY);
                _energyCooldown = 0f;
                OnDataChanged?.Invoke();
            }
        }
    }
}