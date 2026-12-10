using System;
using UnityEngine;
using VContainer.Unity;

namespace Template.Core.Connectivity
{
    /// <summary>Opens the No Internet popup while offline and keeps the game paused behind it.</summary>
    public sealed class NoInternetPopupPresenter : IStartable, IDisposable
    {
        private readonly IConnectivityService connectivity;
        private readonly INoInternetPopupView view;
        private readonly ConnectivityConfig config;
        private readonly Action<ConnectivityStatus> statusChangedHandler;
        private readonly Action<bool> checkingChangedHandler;
        private readonly Action retryHandler;

        private bool isPaused;
        private float timeScaleBeforePause;
        private bool audioPausedBeforePause;

        public NoInternetPopupPresenter(IConnectivityService connectivity, INoInternetPopupView view, ConnectivityConfig config)
        {
            this.connectivity = connectivity;
            this.view = view;
            this.config = config;
            statusChangedHandler = OnStatusChanged;
            checkingChangedHandler = view.SetChecking;
            retryHandler = connectivity.CheckNow;
        }

        void IStartable.Start()
        {
            connectivity.StatusChanged += statusChangedHandler;
            connectivity.CheckingChanged += checkingChangedHandler;
            view.RetryRequested += retryHandler;
            OnStatusChanged(connectivity.Status);
        }

        public void Dispose()
        {
            connectivity.StatusChanged -= statusChangedHandler;
            connectivity.CheckingChanged -= checkingChangedHandler;
            view.RetryRequested -= retryHandler;
            Resume();
        }

        private void OnStatusChanged(ConnectivityStatus status)
        {
            if (status == ConnectivityStatus.Offline)
            {
                view.SetChecking(connectivity.IsChecking);
                view.Show();
                Pause();
            }
            else if (view.IsShown)
            {
                view.Hide();
                Resume();
            }
        }

        private void Pause()
        {
            if (isPaused || !config.PauseGameWhileOffline) return;
            isPaused = true;
            timeScaleBeforePause = Time.timeScale;
            audioPausedBeforePause = AudioListener.pause;
            Time.timeScale = 0f;
            AudioListener.pause = true;
        }

        private void Resume()
        {
            if (!isPaused) return;
            isPaused = false;
            Time.timeScale = timeScaleBeforePause;
            AudioListener.pause = audioPausedBeforePause;
        }
    }
}
