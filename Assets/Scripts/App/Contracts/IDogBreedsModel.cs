using App.Dogs.Core;
using System;
using System.Collections.Generic;

namespace App.Contracts
{
    public interface IDogBreedsModel
    {
        List<DogBreed> Breeds { get; }
        bool IsLoading { get; }
        event Action OnBreedsChanged;
        event Action OnLoadingStateChanged;

        void SetBreeds(List<DogBreed> breeds);
        void SetLoading(bool loading);
    }
}
