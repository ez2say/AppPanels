using UnityEngine;

namespace App.Contracts
{
    public interface IGameObjectPool
    {
        GameObject Get();
        void Return(GameObject gameObject);
        int Count { get; }
    }
}