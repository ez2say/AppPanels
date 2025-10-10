using UnityEngine;
using Zenject;
using App.Weather.Config;

namespace App.Core
{
    [CreateAssetMenu(fileName = "WeatherConfigInstaller", menuName = "Installers/WeatherConfigInstaller")]
    public class WeatherConfigInstaller : ScriptableObjectInstaller<WeatherConfigInstaller>
    {
        [SerializeField] private WeatherConfig _weatherConfig;

        public override void InstallBindings()
        {
            Container.Bind<WeatherConfig>().FromInstance(_weatherConfig).AsSingle();
        }
    }
}