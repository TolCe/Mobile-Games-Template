using System;

namespace Template.Core.Ads
{
    public interface IAdsInitializer
    {
        /// <summary>True once the SDK is initialized and consent allows requesting ads.</summary>
        bool IsInitialized { get; }

        /// <summary>True once setup has finished either way: the SDK is initialized, or ads will stay off this session (disabled in <see cref="AdConfig"/> or consent refused).</summary>
        bool IsSetupComplete { get; }

        /// <summary>Raised once, on the main thread, when <see cref="IsInitialized"/> becomes true. Never raised if ads are disabled in <see cref="AdConfig"/> or consent is refused.</summary>
        event Action Initialized;

        /// <summary>Raised once, on the main thread, when <see cref="IsSetupComplete"/> becomes true.</summary>
        event Action SetupCompleted;

        /// <summary>Gathers consent and initializes the SDK. The bootstrap scene calls this once the device is online; later calls do nothing.</summary>
        void Initialize();
    }
}
