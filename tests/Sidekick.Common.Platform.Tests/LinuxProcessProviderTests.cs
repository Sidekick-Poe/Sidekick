using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Common.Debugging;
using Sidekick.Common.Platform.Linux;
using Sidekick.Common.Platform.Linux.Wayland;
using Sidekick.Common.Platform.Linux.X11;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class LinuxProcessProviderTests
{
    [Fact]
    public async Task Initialize_InASecondSidekick_FollowsNoWindow()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        using var x11 = new X11Connection(NullLogger<X11Connection>.Instance);
        using var kwinFocusWatcher = new KWinFocusWatcher(NullLogger<KWinFocusWatcher>.Instance);
        var provider = new LinuxProcessProvider(x11, kwinFocusWatcher, new AlreadyRunning(), new DebugService(), NullLogger<LinuxProcessProvider>.Instance);

        await provider.Initialize();

        // Without X11 or KWin the first Sidekick assumes the game has focus, so a second one would run every hotkey too.
        Assert.False(x11.IsAvailable);
        Assert.False(provider.IsPathOfExileInFocus);
        Assert.False(provider.IsSidekickInFocus);
    }

    private sealed class AlreadyRunning : IInterprocessService
    {
        public bool IsAlreadyRunning() => true;
    }
}
