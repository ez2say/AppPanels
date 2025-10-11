using App.Clicker.Core;
using App.Contracts;
using App.Dogs.Core;
using App.Weather.Core;
using System;
using UnityEngine;
using Zenject;

namespace App.UI
{
    public class TabNavigationController : IInitializable, IDisposable
    {
        private readonly ITabNavigationView _tabNavigationView;
        private readonly WeatherController _weatherController;
        private readonly ClickerController _clickerController;
        private readonly DogBreedsController _dogBreedsController;
        private readonly ITabController[] _tabControllers;

        private int _currentTabIndex = -1;

        [Inject]
        public TabNavigationController(
            ITabNavigationView tabNavigationView,
            WeatherController weatherController,
            ClickerController clickerController,
            DogBreedsController dogBreedsController)
        {
            _tabNavigationView = tabNavigationView;
            _weatherController = weatherController;
            _clickerController = clickerController;
            _dogBreedsController = dogBreedsController;

            _tabControllers = new ITabController[]
            {
                _clickerController,
                _weatherController,
                _dogBreedsController
            };
        }

        public void Initialize()
        {
            _tabNavigationView.OnTabSelected += SwitchToTab;


        }

        private void SwitchToTab(int tabIndex)
        {
            if (tabIndex == _currentTabIndex)
            {
                return;
            }
            if (_currentTabIndex >= 0 && _currentTabIndex < _tabControllers.Length)
            {
                _tabControllers[_currentTabIndex]?.SetActive(false);
            }
            _currentTabIndex = tabIndex;
            if (_currentTabIndex >= 0 && _currentTabIndex < _tabControllers.Length)
            {
                _tabControllers[_currentTabIndex]?.SetActive(true);
            }
            else
            {
                throw new Exception($"TabNavigationController: Tab index {_currentTabIndex} is out of range");
            }
        }

        public void Dispose()
        {
            _tabNavigationView.OnTabSelected -= SwitchToTab;

            foreach (var controller in _tabControllers)
            {
                controller?.SetActive(false);
            }
        }
    }
}