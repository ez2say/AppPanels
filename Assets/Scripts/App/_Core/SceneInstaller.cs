using UnityEngine;
using Zenject;
using App.RQ;
using App.Contracts;
using App.Weather.Services;
using App.UI.Core;
using App.Weather.Core;
using App.Clicker.Core;

namespace App.Core
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField] private TabNavigationView _tabNavigationView;
        [SerializeField] private WeatherView _weatherView;
        [SerializeField] private ClickerView _clickerView;

        public override void InstallBindings()
        {
            BindInfrastructure();
            BindNavigation();
            BindWeather();
            BindClicker();
        }

        private void BindInfrastructure()
        {
            Container.BindInterfacesAndSelfTo<RequestQueue>().AsSingle();
        }

        private void BindNavigation()
        {
            Container.Bind<TabNavigationView>().FromComponentInHierarchy().AsSingle();
            Container.BindInterfacesAndSelfTo<TabNavigationController>().AsCached();
        }

        private void BindWeather()
        {
            Container.Bind<WeatherView>().FromInstance(_weatherView);
            Container.Bind<IWeatherModel>().To<WeatherModel>().AsTransient();
            Container.Bind<WeatherService>().AsSingle();
            Container.Bind<WeatherController>().AsTransient();
        }

        private void BindClicker()
        {
            Container.Bind<ClickerView>().FromInstance(_clickerView);
            Container.Bind<IClickerModel>().To<ClickerModel>().AsTransient();
            Container.BindInterfacesAndSelfTo<ClickerController>().AsSingle();
        }
    }
}