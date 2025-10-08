using App.Contracts;
using App.UI.Views;
using App.Weather.Core.Controllers;
using System;
using UnityEngine;
using Zenject;

namespace App.UI.Controllers
{
    public class TabNavigationController : IInitializable, IDisposable, ITickable
    {
        private readonly TabNavigationView _tabNavigationView;
        private readonly WeatherController _weatherController;
        private readonly ITabController[] _tabControllers;

        private int _currentTabIndex = -1;

        [Inject]
        public TabNavigationController(
            TabNavigationView tabNavigationView,
            WeatherController weatherController)
        {
            _tabNavigationView = tabNavigationView;
            _weatherController = weatherController;

            _tabControllers = new ITabController[]
            {
                null,
                _weatherController,
                null
            };
        }

        public void Initialize()
        {
            _tabNavigationView.OnTabSelected += SwitchToTab;


        }

        public void Tick()
        {
            if (_currentTabIndex >= 0 && _currentTabIndex < _tabControllers.Length)
            {
                var controller = _tabControllers[_currentTabIndex];
                if (controller is WeatherController weatherController)
                {
                    weatherController.Update();
                }
            }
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
                Debug.LogWarning($"TabNavigationController: Tab index {_currentTabIndex} is out of range");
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