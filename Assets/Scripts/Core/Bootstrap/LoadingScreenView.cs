using PrimeTween;
using TMPro;
using UnityEngine;

namespace Template.Core.Bootstrap
{
    public sealed class LoadingScreenView : MonoBehaviour, ILoadingScreenView
    {
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private TMP_Text versionLabel;

        [Tooltip("Fill of the progress bar: stretched over a masked track and slid in from the left, so its rounded end keeps its shape.")]
        [SerializeField] private RectTransform progressFill;

        [SerializeField] private float progressSmoothing = 0.25f;

        private Tween progressTween;

        private void Awake()
        {
            SetFillPosition(0f);
            if (versionLabel != null) versionLabel.text = "v" + Application.version;
        }

        private void OnDestroy()
        {
            progressTween.Stop();
        }

        public void SetStatus(string text)
        {
            statusLabel.text = text;
        }

        public Tween SetProgress(float progress)
        {
            progressTween.Stop();
            progressTween = Tween.UIAnchoredPositionX(progressFill, FillPositionFor(progress), progressSmoothing, Ease.OutQuad, useUnscaledTime: true);
            return progressTween;
        }

        private void SetFillPosition(float progress)
        {
            var position = progressFill.anchoredPosition;
            position.x = FillPositionFor(progress);
            progressFill.anchoredPosition = position;
        }

        private float FillPositionFor(float progress)
        {
            return -(1f - Mathf.Clamp01(progress)) * progressFill.rect.width;
        }
    }
}
