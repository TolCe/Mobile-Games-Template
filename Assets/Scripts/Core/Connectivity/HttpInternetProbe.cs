using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

namespace Template.Core.Connectivity
{
    /// <summary>Sends a HEAD request to each configured URL until one answers with a 2xx status.</summary>
    public sealed class HttpInternetProbe : IInternetProbe
    {
        private readonly ConnectivityConfig config;

        public HttpInternetProbe(ConnectivityConfig config)
        {
            this.config = config;
        }

        public async Awaitable<bool> IsReachableAsync(CancellationToken cancellation)
        {
            // No network interface at all (airplane mode, Wi-Fi and data off): no request needed.
            if (Application.internetReachability == NetworkReachability.NotReachable) return false;

            var urls = config.ProbeUrls;
            for (var i = 0; i < urls.Count; i++)
            {
                if (cancellation.IsCancellationRequested) return false;
                if (string.IsNullOrWhiteSpace(urls[i])) continue;
                if (await ProbeAsync(urls[i], cancellation)) return true;
            }

            return false;
        }

        private async Awaitable<bool> ProbeAsync(string url, CancellationToken cancellation)
        {
            using var request = UnityWebRequest.Head(url);
            request.timeout = config.RequestTimeout;
            // A captive portal answers by redirecting to its login page; that is not internet access.
            request.redirectLimit = 0;

            using (cancellation.Register(static state => ((UnityWebRequest)state).Abort(), request))
            {
                await request.SendWebRequest();
            }

            var code = request.responseCode;
            return request.result == UnityWebRequest.Result.Success && code >= 200 && code < 300;
        }
    }
}
