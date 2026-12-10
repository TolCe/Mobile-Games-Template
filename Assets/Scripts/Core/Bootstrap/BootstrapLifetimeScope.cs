using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Template.Core.Bootstrap
{
    /// <summary>Scope of the Bootstrap scene (build index 0): runs launch steps behind the loading screen, then loads the first game scene.</summary>
    public sealed class BootstrapLifetimeScope : LifetimeScope
    {
        [SerializeField] private BootstrapConfig config;
        [SerializeField] private LoadingScreenView loadingScreen;

        protected override void Configure(IContainerBuilder builder)
        {
            new BootstrapInstaller(config, loadingScreen).Install(builder);

            // Launch steps run in this order. Add SDK setup (analytics, attribution, remote config, login…)
            // as new IBootstrapStep classes registered here.
            builder.Register<IBootstrapStep, InternetCheckStep>(Lifetime.Singleton);
            builder.Register<IBootstrapStep, AdsSetupStep>(Lifetime.Singleton);
        }
    }
}
