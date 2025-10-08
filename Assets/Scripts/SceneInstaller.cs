using UnityEngine;
using Zenject;
using App.RQ;

namespace Infrastructure.Installers
{
    public class SceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindRequest();
        }

        private void BindRequest()
        {
            Container.BindInterfacesAndSelfTo<RequestQueue>().AsSingle();

            Debug.Log("SceneInstaller: RequestQueue bound");
        }
    }
}