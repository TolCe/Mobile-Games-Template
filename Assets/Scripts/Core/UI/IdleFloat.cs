using PrimeTween;
using UnityEngine;

namespace Template.Core.UI
{
    /// <summary>Gently bobs a UI element up and down forever. Runs on unscaled time so it keeps moving while the game is paused.</summary>
    public sealed class IdleFloat : MonoBehaviour
    {
        [SerializeField] private float distance = 20f;
        [Min(0.1f)]
        [SerializeField] private float duration = 2f;
        [Tooltip("Offsets the start so several elements don't move in sync.")]
        [Min(0f)]
        [SerializeField] private float startDelay;

        private Vector3 restPosition;
        private Tween tween;

        private void OnEnable()
        {
            restPosition = transform.localPosition;
            tween = Tween.LocalPositionY(transform, restPosition.y + distance, duration, Ease.InOutSine,
                cycles: -1, cycleMode: CycleMode.Yoyo, startDelay: startDelay, useUnscaledTime: true);
        }

        private void OnDisable()
        {
            tween.Stop();
            transform.localPosition = restPosition;
        }
    }
}
