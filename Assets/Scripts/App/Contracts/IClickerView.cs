using UnityEngine;
using UnityEngine.UI;

namespace App.Contracts
{
    public interface IClickerView
    {
        Button CoinButton { get; }
        AudioSource AudioSource { get; }
        Transform ParticleContainer { get; }
        Vector3 CoinButtonPosition { get; }

        void UpdateDisplay(int coins, int energy, float cooldown);
        void Show();
        void Hide();
    }
}