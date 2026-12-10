using System;
using System.Threading;
using PrimeTween;
using Template.Core.Ads;
using UnityEngine;

namespace Template.Core.Bootstrap
{
    /// <summary>Starts consent and AdMob setup, and waits for it up to <see cref="BootstrapConfig.AdsSetupTimeout"/>.</summary>
    public sealed class AdsSetupStep : IBootstrapStep
    {
        private readonly IAdsInitializer ads;
        private readonly BootstrapConfig config;

        public AdsSetupStep(IAdsInitializer ads, BootstrapConfig config)
        {
            this.ads = ads;
            this.config = config;
        }

        public string Description => "Preparing...";
        public float Weight => 1f;

        public async Awaitable RunAsync(CancellationToken cancellation)
        {
            ads.Initialize();
            if (ads.IsSetupComplete) return;

            var done = new AwaitableCompletionSource();
            Action onSetupCompleted = () => done.TrySetResult();
            ads.SetupCompleted += onSetupCompleted;
            var timeout = Tween.Delay(done, config.AdsSetupTimeout, static source => source.TrySetResult(), useUnscaledTime: true);
            try
            {
                using (cancellation.Register(static state => ((AwaitableCompletionSource)state).TrySetCanceled(), done))
                {
                    await done.Awaitable;
                }
            }
            finally
            {
                ads.SetupCompleted -= onSetupCompleted;
                timeout.Stop();
            }

            if (!ads.IsSetupComplete) Debug.LogWarning("[Bootstrap] Ads setup timed out; continuing while it finishes in the background.");
        }
    }
}
