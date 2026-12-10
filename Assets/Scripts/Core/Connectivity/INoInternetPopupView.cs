using System;

namespace Template.Core.Connectivity
{
    public interface INoInternetPopupView
    {
        /// <summary>Raised when the player taps Retry.</summary>
        event Action RetryRequested;

        bool IsShown { get; }
        void Show();
        void Hide();

        /// <summary>Shows a busy state and disables Retry while a check runs.</summary>
        void SetChecking(bool checking);
    }
}
