using Sidekick.Common.Platform.Linux.Dependencies;
using Xunit;

namespace Sidekick.Common.Platform.Tests;

public class WebKitGtkDependencyTests
{
    [Theory]
    [InlineData("libwebkit2gtk-4.1.so.0")]
    [InlineData("libwebkit2gtk-4.0.so.37")]
    public void IsAvailable_FindsAWebKitTheWebViewCanUse(string library)
    {
        Assert.True(WebKitGtkDependency.IsAvailable(name => name == library, _ => false));
    }

    [Fact]
    public void IsAvailable_FindsAWebKitByItsPath()
    {
        Assert.True(WebKitGtkDependency.IsAvailable(_ => false, path => path == "/usr/lib64/libwebkit2gtk-4.1.so.0"));
    }

    [Fact]
    public void IsAvailable_MissesASystemWithOnlyWebKitGtk6()
    {
        // Sidekick's WebKitGTK web view only loads 4.0 or 4.1 (GTK 3), so a system with only 6.0 (GTK 4) must get the
        // dependency window instead of a web view that can't start.
        Assert.False(WebKitGtkDependency.IsAvailable(name => name.Contains("webkitgtk-6.0"), path => path.Contains("webkitgtk-6.0")));
    }
}
