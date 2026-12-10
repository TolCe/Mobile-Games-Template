using System.Threading;
using UnityEngine;

namespace Template.Core.Bootstrap
{
    /// <summary>
    /// One piece of launch work run by the bootstrap scene behind the loading screen (internet check, consent, SDK setup, remote config…).
    /// Steps run one after another in the order they are registered in <see cref="BootstrapLifetimeScope"/>.
    /// </summary>
    public interface IBootstrapStep
    {
        /// <summary>Shown on the loading screen while the step runs.</summary>
        string Description { get; }

        /// <summary>Share of the progress bar this step fills, relative to the other steps.</summary>
        float Weight { get; }

        /// <summary>Finishes when the step is done. A step that can hang (a third-party SDK) should give up after a timeout instead of blocking launch.</summary>
        Awaitable RunAsync(CancellationToken cancellation);
    }
}
