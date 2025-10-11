using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;

namespace App.Dogs.Core
{
    public class DogBreedsView : MonoBehaviour,IDogBreedsView
    {
        [Header("Main UI")]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private Transform _breedsListContainer;
        [SerializeField] private GameObject _loadingIndicator;
        [SerializeField] private GameObject _breedItemPrefab;

        [Header("Breed Details Popup")]
        [SerializeField] private GameObject _breedDetailsPopup;
        [SerializeField] private TextMeshProUGUI _popupTitleText;
        [SerializeField] private TextMeshProUGUI _popupDescriptionText;
        [SerializeField] private Button _closePopupButton;
        [SerializeField] private GameObject _popupLoadingIndicator;
        [SerializeField] private ScrollRect _scrollRect;

        private List<GameObject> _breedItems = new List<GameObject>();
        public event Action<string, string> OnBreedClicked;


        private void Start()
        {
            _closePopupButton.onClick.AddListener(HideBreedDetailsPopup);
            HideBreedDetailsPopup();
        }

        public void ShowLoading(bool show)
        {
            _loadingIndicator.SetActive(show);
        }

        public void UpdateBreedsList(List<DogBreed> breeds)
        {
            ClearBreedsList();

            for (int i = 0; i < breeds.Count && i < 10; i++)
            {
                var breed = breeds[i];
                var breedItem = Instantiate(_breedItemPrefab, _breedsListContainer);
                var breedText = breedItem.GetComponentInChildren<TextMeshProUGUI>();
                breedText.text = $"{i + 1} - {breed.Name}";

                var button = breedItem.GetComponent<Button>();
                button.onClick.AddListener(() => OnBreedClicked?.Invoke(breed.Id, breed.Name));

                _breedItems.Add(breedItem);
            }

            ResetScrollPosition();
        }

        private void ResetScrollPosition()
        {
            if (_scrollRect != null)
            {
                _scrollRect.verticalNormalizedPosition = 1f;
                Canvas.ForceUpdateCanvases();
                _scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        public void ShowBreedDetailsPopup(string breedName, string description)
        {
            _popupTitleText.text = breedName;
            _popupDescriptionText.text = description;
            _breedDetailsPopup.SetActive(true);
        }

        public void ShowPopupLoading(bool show)
        {
            _popupLoadingIndicator.SetActive(show);
        }

        public void HideBreedDetailsPopup()
        {
            _breedDetailsPopup.SetActive(false);
        }

        private void ClearBreedsList()
        {
            foreach (var item in _breedItems)
            {
                Destroy(item);
            }
            _breedItems.Clear();
        }

        public void Show()
        {
            gameObject.SetActive(true);
            HideBreedDetailsPopup();
            ResetScrollPosition();
        }

        public void Hide()
        {
            HideBreedDetailsPopup();
            gameObject.SetActive(false);
        }
    }
}