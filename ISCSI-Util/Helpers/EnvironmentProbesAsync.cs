using System;
using System.Threading.Tasks;

namespace ISCSI_Util.Helpers;

/// <summary>
/// Offloads the environment probes that run several shell commands. The UI
/// handlers must never call the synchronous Inspect helpers directly.
/// </summary>
internal static class EnvironmentProbesAsync
{
    internal static Task<IscsiEnvironment.Probe> InspectIscsiAsync(
        Func<IscsiEnvironment.Probe>? inspect = null) =>
        Task.Run(inspect ?? IscsiEnvironment.Inspect);

    internal static Task<bool> CurrentUserHasSudoAsync(Func<bool>? probe = null) =>
        Task.Run(probe ?? SudoEnvironment.CurrentUserHasSudo);
}
