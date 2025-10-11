using App.Contracts;
using System;
using System.Collections.Generic;

namespace App.Dogs.Core
{
    [Serializable]
    public class DogBreedsModel : IDogBreedsModel
    {
        private List<DogBreed> _breeds = new List<DogBreed>();
        private bool _isLoading;

        public List<DogBreed> Breeds => _breeds;
        public bool IsLoading => _isLoading;

        public event Action OnBreedsChanged;
        public event Action OnLoadingStateChanged;

        public void SetBreeds(List<DogBreed> breeds)
        {
            _breeds = breeds;
            OnBreedsChanged?.Invoke();
        }

        public void SetLoading(bool loading)
        {
            if (_isLoading != loading)
            {
                _isLoading = loading;
                OnLoadingStateChanged?.Invoke();
            }
        }
    }
}