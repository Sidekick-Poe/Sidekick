using Microsoft.Extensions.Logging.Abstractions;
using Sidekick.Common.Platform.Linux;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class LinuxInterprocessServiceTests
{
    [Fact]
    public void IsAlreadyRunning_WithoutAnotherSidekick_IsFalseEveryTime()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var service = new LinuxInterprocessService(NullLogger<LinuxInterprocessService>.Instance) { MutexName = NewMutexName() };

        // Asked again by the "already running" check after startup: a second mutex would find the first one.
        Assert.False(service.IsAlreadyRunning());
        Assert.False(service.IsAlreadyRunning());
    }

    [Fact]
    public void IsAlreadyRunning_SeesASidekickFromAnotherSession()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        // Each start from the app menu or a file manager gets its own session, so the other Sidekick's mutex must be the
        // user's cross-session one. A mutex scoped to the session, as before, lives in another namespace and isn't seen.
        var name = NewMutexName();
        using var otherSidekick = new Mutex(false, name, new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false }, out _);
        var service = new LinuxInterprocessService(NullLogger<LinuxInterprocessService>.Instance) { MutexName = name };

        Assert.True(service.IsAlreadyRunning());
    }

    [Fact]
    public void IsAlreadyRunning_InASecondSidekick_DoesNotKeepTheFirstOnesMutex()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        var name = NewMutexName();
        var firstSidekick = new Mutex(false, name, new NamedWaitHandleOptions { CurrentUserOnly = true, CurrentSessionOnly = false }, out _);
        var secondSidekick = new LinuxInterprocessService(NullLogger<LinuxInterprocessService>.Instance) { MutexName = name };
        Assert.True(secondSidekick.IsAlreadyRunning());

        // The first Sidekick exits while the second one's dialog is still open: the next start must find no Sidekick.
        firstSidekick.Dispose();
        var nextStart = new LinuxInterprocessService(NullLogger<LinuxInterprocessService>.Instance) { MutexName = name };

        Assert.False(nextStart.IsAlreadyRunning());
        Assert.True(secondSidekick.IsAlreadyRunning());
    }

    private static string NewMutexName() => $"sidekick-test-{Guid.NewGuid()}";
}
