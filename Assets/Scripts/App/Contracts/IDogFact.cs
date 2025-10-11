using App.Dogs.Core;
using System;

namespace App.Contracts
{
    public interface IDogFactModel
    {
        DogBreedFact CurrentFact { get; }
        bool IsLoading { get; }
        event Action OnFactChanged;
        event Action OnLoadingStateChanged;

        void SetFact(DogBreedFact fact);
        void SetLoading(bool loading);
        void Clear();
    }
}