using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Template.Core.Connectivity
{
    /// <summary>Full-screen blocker shown while offline. Lives across scene loads; its own Canvas sorts above every game UI.</summary>
    [RequireComponent(typeof(Canvas), typeof(CanvasGroup))]
    public sealed class NoInternetPopupView : MonoBehaviour, INoInternetPopupView
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform panel;
        [SerializeField] private RectTransform badge;
        [SerializeField] private Button retryButton;
        [SerializeField] private GameObject retryLabel;
        [SerializeField] private RectTransform checkingSpinner;

        [Tooltip("Enabled only when the current scene has no EventSystem, so Retry stays clickable in any scene.")]
        [SerializeField] private GameObject fallbackEventSystem;

        [SerializeField] private float fadeDuration = 0.25f;

        private Sequence transition;
        private Tween spin;
        private Tween buttonPress;

        public event Action RetryRequested;

        public bool IsShown { get; private set; }

        private void Awake()
        {
            canvas.enabled = false;
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            fallbackEventSystem.SetActive(false);
            ShowChecking(false);
            retryButton.onClick.AddListener(OnRetryClicked);
        }

        private void OnDestroy()
        {
            retryButton.onClick.RemoveListener(OnRetryClicked);
            transition.Stop();
            spin.Stop();
            buttonPress.Stop();
        }

        public void Show()
        {
            if (IsShown) return;
            IsShown = true;

            fallbackEventSystem.SetActive(EventSystem.current == null);
            canvas.enabled = true;
            canvasGroup.blocksRaycasts = true;

            transition.Stop();
            badge.localScale = Vector3.one;
            transition = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Alpha(canvasGroup, 1f, fadeDuration, useUnscaledTime: true))
                .Group(Tween.Scale(panel, 0.8f, 1f, fadeDuration * 1.6f, Ease.OutBack, useUnscaledTime: true))
                .Chain(Tween.PunchScale(badge, new Vector3(0.15f, 0.15f, 0f), 0.4f, useUnscaledTime: true));
        }

        public void Hide()
        {
            if (!IsShown) return;
            IsShown = false;
            canvasGroup.blocksRaycasts = false;

            transition.Stop();
            transition = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Alpha(canvasGroup, 0f, fadeDuration, useUnscaledTime: true))
                .Group(Tween.Scale(panel, 0.9f, fadeDuration, Ease.InBack, useUnscaledTime: true))
                .ChainCallback(this, static view => view.OnHidden());
        }

        public void SetChecking(bool checking)
        {
            retryButton.interactable = !checking;
            ShowChecking(checking);
        }

        private void ShowChecking(bool checking)
        {
            retryLabel.SetActive(!checking);
            checkingSpinner.gameObject.SetActive(checking);
            spin.Stop();
            if (checking)
            {
                spin = Tween.LocalEulerAngles(checkingSpinner, Vector3.zero, new Vector3(0f, 0f, -360f), 0.8f,
                    Ease.Linear, cycles: -1, useUnscaledTime: true);
            }
        }

        private void OnHidden()
        {
            canvas.enabled = false;
            fallbackEventSystem.SetActive(false);
        }

        private void OnRetryClicked()
        {
            buttonPress.Complete();
            buttonPress = Tween.PunchScale(retryButton.transform, new Vector3(-0.08f, -0.08f, 0f), 0.25f, useUnscaledTime: true);
            RetryRequested?.Invoke();
        }
    }
}
