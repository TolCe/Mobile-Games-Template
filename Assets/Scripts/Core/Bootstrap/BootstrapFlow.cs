using System.Collections.Generic;
using System.Threading;
using PrimeTween;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Template.Core.Bootstrap
{
    /// <summary>Runs every <see cref="IBootstrapStep"/> in order behind the loading screen, then loads the first game scene.</summary>
    public sealed class BootstrapFlow : IAsyncStartable
    {
        /// <summary>SessionState key the editor uses to send Play mode back to the scene that was open (see BootstrapPlayModeStarter).</summary>
        public const string EditorReturnSceneKey = "Template.Bootstrap.ReturnScene";

        private const float SceneReadyProgress = 0.9f;

        private readonly BootstrapConfig config;
        private readonly IReadOnlyList<IBootstrapStep> steps;
        private readonly ILoadingScreenView view;

        public BootstrapFlow(BootstrapConfig config, IReadOnlyList<IBootstrapStep> steps, ILoadingScreenView view)
        {
            this.config = config;
            this.steps = steps;
            this.view = view;
        }

        public async Awaitable StartAsync(CancellationToken cancellation)
        {
            var startTime = Time.realtimeSinceStartup;
            var totalWeight = config.SceneLoadWeight;
            for (var i = 0; i < steps.Count; i++)
            {
                totalWeight += Mathf.Max(0f, steps[i].Weight);
            }
            if (totalWeight <= 0f) totalWeight = 1f;

            var completedWeight = 0f;
            for (var i = 0; i < steps.Count; i++)
            {
                var step = steps[i];
                view.SetStatus(step.Description);
                await step.RunAsync(cancellation);
                completedWeight += Mathf.Max(0f, step.Weight);
                view.SetProgress(completedWeight / totalWeight);
            }

            view.SetStatus(config.LoadingSceneText);
            var load = LoadFirstScene();
            if (load == null) return;
            load.allowSceneActivation = false;
            while (load.progress < SceneReadyProgress)
            {
                view.SetProgress((completedWeight + config.SceneLoadWeight * load.progress / SceneReadyProgress) / totalWeight);
                await Awaitable.NextFrameAsync(cancellation);
            }

            var remaining = config.MinimumDuration - (Time.realtimeSinceStartup - startTime);
            if (remaining > 0f)
            {
                await Tween.Delay(remaining, useUnscaledTime: true).SetCancellationToken(cancellation);
            }

            await view.SetProgress(1f);
            load.allowSceneActivation = true;
        }

        private AsyncOperation LoadFirstScene()
        {
#if UNITY_EDITOR
            var returnScene = UnityEditor.SessionState.GetString(EditorReturnSceneKey, string.Empty);
            UnityEditor.SessionState.EraseString(EditorReturnSceneKey);
            if (!string.IsNullOrEmpty(returnScene))
            {
                // Works for scenes outside the build list too, so any scene can be played through the bootstrap.
                return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                    returnScene, new LoadSceneParameters(LoadSceneMode.Single));
            }
#endif
            if (!Application.CanStreamedLevelBeLoaded(config.FirstScene))
            {
                Debug.LogError($"[Bootstrap] First scene \"{config.FirstScene}\" is not in the build scene list. Create it and add it after Bootstrap, or change First Scene in BootstrapConfig.");
                return null;
            }

            return SceneManager.LoadSceneAsync(config.FirstScene, LoadSceneMode.Single);
        }
    }
}
