using System;
using VContainer;
using VContainer.Unity;

namespace Template.Core.Bootstrap
{
    public sealed class BootstrapInstaller : IInstaller
    {
        private readonly BootstrapConfig config;
        private readonly LoadingScreenView loadingScreen;

        public BootstrapInstaller(BootstrapConfig config, LoadingScreenView loadingScreen)
        {
            this.config = config;
            this.loadingScreen = loadingScreen;
        }

        public void Install(IContainerBuilder builder)
        {
            if (config == null) throw new InvalidOperationException("No BootstrapConfig is assigned on the BootstrapLifetimeScope.");
            if (loadingScreen == null) throw new InvalidOperationException("No LoadingScreenView is assigned on the BootstrapLifetimeScope.");

            builder.RegisterInstance(config);
            builder.RegisterComponent(loadingScreen).As<ILoadingScreenView>();
            builder.RegisterEntryPoint<BootstrapFlow>();
        }
    }
}
