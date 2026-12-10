using System;
using System.Threading;
using UnityEngine;

namespace Template.Core.Connectivity
{
    /// <summary>Tracks whether the device can reach the internet. Checks at launch, periodically, and when the app regains focus.</summary>
    public interface IConnectivityService
    {
        ConnectivityStatus Status { get; }

        /// <summary>True when the last check succeeded, or always when internet is not required in <see cref="ConnectivityConfig"/>.</summary>
        bool IsOnline { get; }

        /// <summary>True while a check is in flight.</summary>
        bool IsChecking { get; }

        /// <summary>Raised on the main thread when <see cref="Status"/> changes.</summary>
        event Action<ConnectivityStatus> StatusChanged;

        /// <summary>Raised on the main thread when a check starts (true) or finishes (false).</summary>
        event Action<bool> CheckingChanged;

        /// <summary>Runs a check now instead of waiting for the next scheduled one. Ignored while a check is already running.</summary>
        void CheckNow();

        /// <summary>Completes once <see cref="IsOnline"/> is true; immediately if it already is.</summary>
        Awaitable WaitUntilOnlineAsync(CancellationToken cancellation);
    }
}
