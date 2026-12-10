using System;
using System.Collections.Generic;
using UnityEngine;

namespace Template.Core.Connectivity
{
    /// <summary>How the internet check runs. Assigned on the ProjectLifetimeScope prefab.</summary>
    [CreateAssetMenu(fileName = "ConnectivityConfig", menuName = "Template/Connectivity Config")]
    public sealed class ConnectivityConfig : ScriptableObject
    {
        [Tooltip("When on, the game blocks behind the No Internet popup while offline. When off, no checks run and the device is always treated as online.")]
        [SerializeField] private bool requireInternet = true;

        [Header("Probe")]
        [Tooltip("Lightweight URLs that answer with a 2xx status. Tried in order; the device is online if any of them answers. Add your own backend for regions where these are blocked.")]
        [SerializeField] private string[] probeUrls =
        {
            "https://connectivitycheck.gstatic.com/generate_204",
            "https://captive.apple.com/hotspot-detect.html",
            "https://www.cloudflare.com/cdn-cgi/trace"
        };

        [Tooltip("Seconds before a single probe request gives up.")]
        [Range(1, 30)]
        [SerializeField] private int requestTimeout = 5;

        [Header("Schedule")]
        [Tooltip("Seconds between checks while online.")]
        [Min(1f)]
        [SerializeField] private float checkInterval = 15f;

        [Tooltip("Seconds between automatic re-checks while offline.")]
        [Min(1f)]
        [SerializeField] private float offlineRetryInterval = 3f;

        [Tooltip("Failed periodic checks in a row before the device counts as offline. Filters out one-off timeouts. The launch check and a missing network interface go offline at once.")]
        [Min(1)]
        [SerializeField] private int failuresBeforeOffline = 2;

        [Header("Popup")]
        [Tooltip("Set Time.timeScale to 0 and pause AudioListener while the No Internet popup is open.")]
        [SerializeField] private bool pauseGameWhileOffline = true;

        public bool RequireInternet => requireInternet;
        public IReadOnlyList<string> ProbeUrls => probeUrls ?? Array.Empty<string>();
        public int RequestTimeout => requestTimeout;
        public float CheckInterval => checkInterval;
        public float OfflineRetryInterval => offlineRetryInterval;
        public int FailuresBeforeOffline => failuresBeforeOffline;
        public bool PauseGameWhileOffline => pauseGameWhileOffline;
    }
}
