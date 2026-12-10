using System.Threading;
using Template.Core.Connectivity;
using UnityEngine;

namespace Template.Core.Bootstrap
{
    /// <summary>Holds launch until the device is online. The No Internet popup opens on its own while offline.</summary>
    public sealed class InternetCheckStep : IBootstrapStep
    {
        private readonly IConnectivityService connectivity;

        public InternetCheckStep(IConnectivityService connectivity)
        {
            this.connectivity = connectivity;
        }

        public string Description => "Checking connection...";
        public float Weight => 1f;

        public Awaitable RunAsync(CancellationToken cancellation)
        {
            return connectivity.WaitUntilOnlineAsync(cancellation);
        }
    }
}
