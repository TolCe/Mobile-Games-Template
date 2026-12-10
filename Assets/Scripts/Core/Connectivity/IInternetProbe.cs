using System.Threading;
using UnityEngine;

namespace Template.Core.Connectivity
{
    /// <summary>One reachability test. Swap the implementation to probe your own backend.</summary>
    public interface IInternetProbe
    {
        Awaitable<bool> IsReachableAsync(CancellationToken cancellation);
    }
}
