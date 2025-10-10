using System;

namespace App.Contracts
{
    public interface IClickerModel
    {
        int Coins { get; }
        int Energy { get; }
        float EnergyCooldown { get; }
        event Action OnDataChanged;

        void AddCoin();
        bool TrySpendEnergy();
        void UpdateEnergy(float deltaTime);
    }
}