using App.Contracts;
using System;


namespace App.Dogs.Core
{
    [Serializable]
    public class DogFactModel : IDogFactModel
    {
        private DogBreedFact _currentFact;
        private bool _isLoading;

        public DogBreedFact CurrentFact => _currentFact;
        public bool IsLoading => _isLoading;

        public event Action OnFactChanged;
        public event Action OnLoadingStateChanged;

        public void SetFact(DogBreedFact fact)
        {
            _currentFact = fact;
            OnFactChanged?.Invoke();
        }

        public void SetLoading(bool loading)
        {
            if (_isLoading != loading)
            {
                _isLoading = loading;
                OnLoadingStateChanged?.Invoke();
            }
        }

        public void Clear()
        {
            _currentFact = null;
            OnFactChanged?.Invoke();
        }
    }
}