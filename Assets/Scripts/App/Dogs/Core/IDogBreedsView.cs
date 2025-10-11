using System.Collections.Generic;
using System;
using UnityEngine;

namespace App.Dogs.Core
{
    public interface IDogBreedsView
    {
        event Action<string, string> OnBreedClicked;

        void Show();
        void Hide();
        void ShowLoading(bool show);
        void ShowPopupLoading(bool show);


        void UpdateBreedsList(List<DogBreed> breeds);
        void ShowBreedDetailsPopup(string breedName, string description);
        void HideBreedDetailsPopup();
    }
}