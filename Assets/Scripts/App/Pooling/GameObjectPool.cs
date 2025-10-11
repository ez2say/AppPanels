using App.Contracts;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace App.Pooling
{
    public class GameObjectPool : IGameObjectPool
    {
        private readonly Queue<GameObject> _pool = new Queue<GameObject>();
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly DiContainer _container;

        public int Count => _pool.Count;

        public GameObjectPool(GameObject prefab, Transform parent, DiContainer container, int initialSize = 5)
        {
            _prefab = prefab;
            _parent = parent;
            _container = container;

            Prewarm(initialSize);
        }

        public GameObject Get()
        {
            if (_pool.Count == 0)
            {
                CreateNewObject();
            }

            var obj = _pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }

        public void Return(GameObject gameObject)
        {
            gameObject.SetActive(false);
            _pool.Enqueue(gameObject);
        }

        private void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                CreateNewObject();
            }
        }

        private void CreateNewObject()
        {
            var obj = _container.InstantiatePrefab(_prefab, _parent);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }
}