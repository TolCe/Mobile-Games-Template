using UnityEngine;

namespace Template.Core.Bootstrap
{
    /// <summary>Launch flow settings. Assigned on the BootstrapLifetimeScope in the Bootstrap scene.</summary>
    [CreateAssetMenu(fileName = "BootstrapConfig", menuName = "Template/Bootstrap Config")]
    public sealed class BootstrapConfig : ScriptableObject
    {
        [Tooltip("Scene loaded once every bootstrap step has finished. Must be in the Build Profile's scene list.")]
        [SerializeField] private string firstScene = "Game";

        [Tooltip("The loading screen stays up at least this many seconds so it never just flashes.")]
        [Min(0f)]
        [SerializeField] private float minimumDuration = 1f;

        [Tooltip("Share of the progress bar used by loading the first scene, relative to the steps' weights.")]
        [Min(0f)]
        [SerializeField] private float sceneLoadWeight = 1f;

        [SerializeField] private string loadingSceneText = "Loading...";

        [Header("Ads")]
        [Tooltip("Seconds to wait for consent and AdMob setup before continuing without it. Ads keep initializing in the background.")]
        [Min(0f)]
        [SerializeField] private float adsSetupTimeout = 10f;

        public string FirstScene => firstScene;
        public float MinimumDuration => minimumDuration;
        public float SceneLoadWeight => sceneLoadWeight;
        public string LoadingSceneText => loadingSceneText;
        public float AdsSetupTimeout => adsSetupTimeout;
    }
}
