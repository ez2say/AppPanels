using UnityEngine;
using Zenject;
using App.Clicker;

namespace App.Core
{
    [CreateAssetMenu(fileName = "ClickerConfigInstaller", menuName = "Installers/ClickerConfigInstaller")]
    public class ClickerConfigInstaller : ScriptableObjectInstaller<ClickerConfigInstaller>
    {
        [SerializeField] private ClickerConfig _clickerConfig;

        public override void InstallBindings()
        {
            Container.Bind<ClickerConfig>().FromInstance(_clickerConfig).AsSingle();
        }
    }
}