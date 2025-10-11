using UnityEngine;

namespace App.Contracts
{
    public interface IGameObjectPoolFactory
    {
        IGameObjectPool Create(GameObject prefab, Transform parent, int initialSize = 5);
    }
}