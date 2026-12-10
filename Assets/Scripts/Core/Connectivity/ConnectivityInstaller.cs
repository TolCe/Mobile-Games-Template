using System;
using VContainer;
using VContainer.Unity;

namespace Template.Core.Connectivity
{
    public sealed class ConnectivityInstaller : IInstaller
    {
        private readonly ConnectivityConfig config;
        private readonly NoInternetPopupView popupPrefab;

        public ConnectivityInstaller(ConnectivityConfig config, NoInternetPopupView popupPrefab)
        {
            this.config = config;
            this.popupPrefab = popupPrefab;
        }

        public void Install(IContainerBuilder builder)
        {
            if (config == null)
            {
                throw new InvalidOperationException("No ConnectivityConfig is assigned on the ProjectLifetimeScope prefab.");
            }

            if (popupPrefab == null)
            {
                throw new InvalidOperationException("No No Internet popup prefab is assigned on the ProjectLifetimeScope prefab.");
            }

            builder.RegisterInstance(config);
            builder.Register<IInternetProbe, HttpInternetProbe>(Lifetime.Singleton);
            builder.RegisterEntryPoint<ConnectivityService>().As<IConnectivityService>();
            builder.RegisterComponentInNewPrefab(popupPrefab, Lifetime.Singleton)
                .DontDestroyOnLoad()
                .As<INoInternetPopupView>();
            builder.RegisterEntryPoint<NoInternetPopupPresenter>();
        }
    }
}
