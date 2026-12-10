using Template.Core.Ads;
using Template.Core.Connectivity;
using Template.Core.Haptic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Template.Core
{
    /// <summary>Root scope for the whole app. Lives across scene loads and is the parent of every scene's LifetimeScope. Register app-wide services here.</summary>
    public sealed class ProjectLifetimeScope : LifetimeScope
    {
        [SerializeField] private AdConfig adConfig;
        [SerializeField] private ConnectivityConfig connectivityConfig;
        [SerializeField] private NoInternetPopupView noInternetPopup;

        protected override void Configure(IContainerBuilder builder)
        {
            new HapticInstaller().Install(builder);
            new AdInstaller(adConfig).Install(builder);
            new ConnectivityInstaller(connectivityConfig, noInternetPopup).Install(builder);
        }
    }
}
