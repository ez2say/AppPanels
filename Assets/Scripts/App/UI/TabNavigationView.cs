using UnityEngine;
using UnityEngine.UI;
using System;

namespace App.UI.Views
{
    public class TabNavigationView : MonoBehaviour
    {
        [SerializeField] private Button _clickerTabButton;
        [SerializeField] private Button _weatherTabButton;
        [SerializeField] private Button _factsTabButton;

        public event Action<int> OnTabSelected;

        private void Awake()
        {
            SetupButtonListeners();
        }

        private void SetupButtonListeners()
        {
            _weatherTabButton.onClick.AddListener(() => OnTabSelected?.Invoke(1));
            _clickerTabButton.onClick.AddListener(() => OnTabSelected?.Invoke(0));
            _factsTabButton.onClick.AddListener(() => OnTabSelected?.Invoke(2));
        }

        private void OnDestroy()
        {
            _clickerTabButton?.onClick.RemoveAllListeners();
            _weatherTabButton?.onClick.RemoveAllListeners();
            _factsTabButton?.onClick.RemoveAllListeners();
        }
    }
}