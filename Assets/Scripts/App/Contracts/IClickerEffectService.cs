using UnityEngine;

namespace App.Contracts
{
    public interface IClickerEffectService
    {
        void PlayClickEffects(Vector3 position, Transform buttonTransform = null);
    }
}