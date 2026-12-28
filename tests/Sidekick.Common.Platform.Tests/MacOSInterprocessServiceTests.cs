using Sidekick.Common.Platform.MacOS;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class MacOSInterprocessServiceTests
{
    [Fact]
    public void IsAlreadyRunning_OnlyForTheSecondInstance()
    {
        if (!OperatingSystem.IsMacOS()) return;

        var path = Path.GetTempFileName();
        try
        {
            var first = new MacOSInterprocessService { LockPath = path };
            var second = new MacOSInterprocessService { LockPath = path };

            Assert.False(first.IsAlreadyRunning());
            Assert.False(first.IsAlreadyRunning());
            Assert.True(second.IsAlreadyRunning());
            GC.KeepAlive(first);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
