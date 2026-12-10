using System;
using System.Collections.Generic;
using System.Threading;
using PrimeTween;
using UnityEngine;
using VContainer.Unity;

namespace Template.Core.Connectivity
{
    /// <summary>Probes the internet at launch, on a timer and whenever the app regains focus, and publishes the result.</summary>
    public sealed class ConnectivityService : IConnectivityService, IStartable, IDisposable
    {
        private readonly ConnectivityConfig config;
        private readonly IInternetProbe probe;
        private readonly List<AwaitableCompletionSource> onlineWaiters = new List<AwaitableCompletionSource>();
        private readonly Action<bool> focusChangedHandler;

        private CancellationTokenSource lifetime;
        private Tween scheduleDelay;
        private int consecutiveFailures;

        public ConnectivityService(ConnectivityConfig config, IInternetProbe probe)
        {
            this.config = config;
            this.probe = probe;
            focusChangedHandler = OnFocusChanged;
        }

        public ConnectivityStatus Status { get; private set; } = ConnectivityStatus.Unknown;
        public bool IsOnline => Status == ConnectivityStatus.Online;
        public bool IsChecking { get; private set; }

        public event Action<ConnectivityStatus> StatusChanged;
        public event Action<bool> CheckingChanged;

        void IStartable.Start()
        {
            if (!config.RequireInternet)
            {
                SetStatus(ConnectivityStatus.Online);
                return;
            }

            lifetime = new CancellationTokenSource();
            Application.focusChanged += focusChangedHandler;
            RunScheduleAsync(lifetime.Token);
        }

        public void Dispose()
        {
            Application.focusChanged -= focusChangedHandler;
            if (lifetime != null)
            {
                lifetime.Cancel();
                lifetime.Dispose();
                lifetime = null;
            }

            for (var i = 0; i < onlineWaiters.Count; i++)
            {
                onlineWaiters[i].TrySetCanceled();
            }
            onlineWaiters.Clear();
        }

        public void CheckNow()
        {
            // The schedule loop is waiting on this delay; completing it runs the next check right away.
            if (!IsChecking && scheduleDelay.isAlive) scheduleDelay.Complete();
        }

        public Awaitable WaitUntilOnlineAsync(CancellationToken cancellation)
        {
            var source = new AwaitableCompletionSource();
            if (IsOnline)
            {
                source.SetResult();
                return source.Awaitable;
            }

            onlineWaiters.Add(source);
            if (cancellation.CanBeCanceled)
            {
                cancellation.Register(static state => ((AwaitableCompletionSource)state).TrySetCanceled(), source);
            }
            return source.Awaitable;
        }

        private async void RunScheduleAsync(CancellationToken cancellation)
        {
            try
            {
                while (!cancellation.IsCancellationRequested)
                {
                    await CheckAsync(cancellation);

                    // A failed check while still online is confirmed on the short interval.
                    // Unscaled, so checks keep running while the popup has the game paused.
                    var interval = IsOnline && consecutiveFailures == 0 ? config.CheckInterval : config.OfflineRetryInterval;
                    scheduleDelay = Tween.Delay(interval, useUnscaledTime: true).SetCancellationToken(cancellation);
                    await scheduleDelay;
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private async Awaitable CheckAsync(CancellationToken cancellation)
        {
            SetChecking(true);
            bool reachable;
            try
            {
                reachable = await probe.IsReachableAsync(cancellation);
            }
            finally
            {
                SetChecking(false);
            }

            if (cancellation.IsCancellationRequested) return;

            if (reachable)
            {
                consecutiveFailures = 0;
                SetStatus(ConnectivityStatus.Online);
                return;
            }

            consecutiveFailures++;
            var definitelyOffline = Status == ConnectivityStatus.Unknown
                || Application.internetReachability == NetworkReachability.NotReachable;
            if (definitelyOffline || consecutiveFailures >= config.FailuresBeforeOffline)
            {
                SetStatus(ConnectivityStatus.Offline);
            }
        }

        private void OnFocusChanged(bool hasFocus)
        {
            if (hasFocus) CheckNow();
        }

        private void SetChecking(bool checking)
        {
            if (IsChecking == checking) return;
            IsChecking = checking;
            CheckingChanged?.Invoke(checking);
        }

        private void SetStatus(ConnectivityStatus status)
        {
            if (Status == status) return;
            Status = status;
            Debug.Log($"[Connectivity] {status}");

            if (status == ConnectivityStatus.Online && onlineWaiters.Count > 0)
            {
                var waiters = onlineWaiters.ToArray();
                onlineWaiters.Clear();
                for (var i = 0; i < waiters.Length; i++)
                {
                    waiters[i].TrySetResult();
                }
            }

            StatusChanged?.Invoke(status);
        }
    }
}
