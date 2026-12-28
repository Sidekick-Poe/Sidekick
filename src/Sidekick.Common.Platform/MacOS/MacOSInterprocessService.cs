using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// Tells whether another Sidekick of the same user is running, through a locked file. The system releases the lock when
/// the process ends, also after a crash.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
public class MacOSInterprocessService : IInterprocessService
{
    private readonly Lock sync = new();

    private FileStream? lockFile;

    /// <summary>
    /// Tests use their own file, so a running Sidekick doesn't count.
    /// </summary>
    internal string LockPath { get; init; } = SidekickPaths.GetDataFilePath("sidekick.lock");

    /// <inheritdoc />
    public bool IsAlreadyRunning()
    {
        lock (sync)
        {
            try
            {
                lockFile ??= new FileStream(LockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                return false;
            }
            catch (IOException)
            {
                return true;
            }
        }
    }
}
