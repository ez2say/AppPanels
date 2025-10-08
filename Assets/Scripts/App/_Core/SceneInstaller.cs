using UnityEngine;
using Zenject;
using App.UI.Views;
using App.RQ;
using App.UI.Controllers;
using App.Weather.UI;
using App.Contracts;
using App.Weather.Services;
using App.Weather.Core.Controllers;
using App.Weather.Models;

namespace Infrastructure.Installers
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField] private TabNavigationView _tabNavigationView;
        [SerializeField] private WeatherView _weatherView;

        public override void InstallBindings()
        {
            BindInfrastructure();
            BindNavigation();
            BindWeather();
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
    }
}