using UnityEngine;
using Zenject;
using App.RQ;
using App.Contracts;
using App.Weather.Services;
using App.Weather.Core;
using App.Clicker.Core;
using App.Pooling;
using App.Dogs.Core;
using App.Clicker;
using App.Dogs.Services;
using App.UI;

namespace App.Core
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField] private TabNavigationView _tabNavigationView;
        [SerializeField] private WeatherView _weatherView;
        [SerializeField] private ClickerView _clickerView;
        [SerializeField] private DogBreedsView _dogBreedsView;

        public override void InstallBindings()
        {
            BindInfrastructure();
            BindNavigation();
            BindWeather();
            BindClicker();
            BindDogs();
        }

        private void BindNavigation()
        {
            Container.Bind<ITabNavigationView>().To<TabNavigationView>().FromInstance(_tabNavigationView);
            Container.BindInterfacesAndSelfTo<TabNavigationController>().AsCached();
        }

        private void BindWeather()
        {
            Container.Bind<IWeatherView>().To<WeatherView>().FromInstance(_weatherView);
            Container.Bind<IWeatherModel>().To<WeatherModel>().AsTransient();
            Container.Bind<IWeatherService>().To<WeatherService>().AsSingle();
            Container.BindInterfacesAndSelfTo<WeatherController>().AsSingle();
        }


        private void BindClicker()
        {
            Container.Bind<IClickerView>().To<ClickerView>().FromInstance(_clickerView);
            Container.Bind<IClickerModel>().To<ClickerModel>().AsSingle();
            Container.Bind<IClickerEffectService>().To<ClickEffectsService>().AsSingle();
            Container.BindInterfacesAndSelfTo<ClickerController>().AsSingle();

            Container.Bind<AudioSource>().FromInstance(_clickerView.AudioSource);
            Container.Bind<Transform>().FromInstance(_clickerView.ParticleContainer);
        }

        private void BindInfrastructure()
        {
            Container.BindInterfacesAndSelfTo<RequestQueue>().AsSingle();
            Container.Bind<IGameObjectPoolFactory>().To<GameObjectPoolFactory>().AsSingle();
        }

        private void BindDogs()
        {
            Container.Bind<IDogApiService>().To<DogApiService>().AsSingle();
            Container.Bind<IDogBreedsModel>().To<DogBreedsModel>().AsTransient();
            Container.Bind<IDogFactModel>().To<DogFactModel>().AsTransient();
            Container.BindInterfacesAndSelfTo<DogBreedsController>().AsSingle();
            Container.Bind<IDogBreedsView>().To<DogBreedsView>().FromInstance(_dogBreedsView);
        }
    }
}