using PrimeTween;

namespace Template.Core.Bootstrap
{
    public interface ILoadingScreenView
    {
        void SetStatus(string text);

        /// <summary>Animates the progress bar to <paramref name="progress"/> (0–1). Await the returned tween to wait for the bar.</summary>
        Tween SetProgress(float progress);
    }
}
