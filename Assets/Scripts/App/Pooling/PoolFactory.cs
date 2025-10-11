using App.Contracts;
using UnityEngine;
using Zenject;

namespace App.Pooling
{
    public class GameObjectPoolFactory : IGameObjectPoolFactory
    {
        private readonly DiContainer _container;

        public GameObjectPoolFactory(DiContainer container)
        {
            _container = container;
        }

        public IGameObjectPool Create(GameObject prefab, Transform parent, int initialSize = 5)
        {
            return new GameObjectPool(prefab, parent, _container, initialSize);
        }
    }
}
