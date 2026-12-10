using Template.Core.Bootstrap;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Template.Editor.Bootstrap
{
    /// <summary>
    /// Makes Play mode start from the Bootstrap scene, like a device build, so services, the internet check and ads
    /// are set up before gameplay. After bootstrapping, the scene that was open in the editor is loaded instead of the first scene.
    /// </summary>
    [InitializeOnLoad]
    public static class BootstrapPlayModeStarter
    {
        public const string BootstrapScenePath = "Assets/Scenes/Bootstrap.unity";
        private const string MenuPath = "Tools/Bootstrap/Play From Bootstrap";
        private const string EnabledKey = "Template.Bootstrap.PlayFromBootstrap";

        static BootstrapPlayModeStarter()
        {
            EditorApplication.delayCall += Apply;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static bool Enabled
        {
            get => EditorPrefs.GetBool(EnabledKey, true);
            set => EditorPrefs.SetBool(EnabledKey, value);
        }

        [MenuItem(MenuPath, priority = 0)]
        private static void Toggle()
        {
            Enabled = !Enabled;
            Apply();
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        private static void Apply()
        {
            EditorSceneManager.playModeStartScene = Enabled
                ? AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScenePath)
                : null;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode) return;

            Apply();
            var activeScene = SceneManager.GetActiveScene().path;
            if (Enabled && EditorSceneManager.playModeStartScene != null
                && !string.IsNullOrEmpty(activeScene) && activeScene != BootstrapScenePath)
            {
                SessionState.SetString(BootstrapFlow.EditorReturnSceneKey, activeScene);
            }
            else
            {
                SessionState.EraseString(BootstrapFlow.EditorReturnSceneKey);
            }
        }
    }
}
