using System.Runtime.Versioning;
using Microsoft.Extensions.Logging;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Tells whether another Sidekick of the same user is running. A named mutex without options is only seen within one
/// process session on Linux, and on KDE each start from the app menu, a file manager or a new terminal gets its own
/// session, so this one is shared by all sessions of the user, and only by them.
/// </summary>
[SupportedOSPlatform(PlatformNames.Linux)]
public class LinuxInterprocessService(ILogger<LinuxInterprocessService> logger) : IInterprocessService
{
#if DEBUG
    private const string ApplicationProcessGuid = "a849007e-44a1-4eac-8cf4-721f3e34c1e8";
#else
    private const string ApplicationProcessGuid = "93c46709-7db2-4334-8aa3-28d473e66041";
#endif

    private readonly Lock sync = new();

    /// <summary>
    /// Tests use their own name, so a running Sidekick doesn't count.
    /// </summary>
    internal string MutexName { get; init; } = ApplicationProcessGuid;

    private Mutex? mutex;

    private bool? isAlreadyRunning;

    /// <inheritdoc />
    public bool IsAlreadyRunning()
    {
        // Called during startup and again by the "already running" check, so the answer is kept: a second mutex in the
        // same process would find the first and report this Sidekick as the other one. After a failure the next call
        // tries again.
        lock (sync)
        {
            if (isAlreadyRunning is { } known)
            {
                return known;
            }

            try
            {
                // Never owned: only whether it already existed matters.
                var options = new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false };
                var created = new Mutex(false, MutexName, options, out var createdNew);
                if (createdNew)
                {
                    // Kept as long as this Sidekick runs, so later starts find it.
                    mutex = created;
                }
                else
                {
                    // This Sidekick exits soon. Holding the mutex would let it outlive the first one, so every later start
                    // would find a Sidekick that runs no hotkeys.
                    created.Dispose();
                }

                isAlreadyRunning = !createdNew;
                return !createdNew;
            }
            catch (Exception e)
            {
                logger.LogWarning(e, "[Interprocess] Could not check whether another Sidekick is running, starting anyway.");
                return false;
            }
        }
    }
}
