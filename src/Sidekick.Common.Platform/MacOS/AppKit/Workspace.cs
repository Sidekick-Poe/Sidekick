using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.MacOS.AppKit;

/// <summary>
/// Reads and changes which application has focus.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
internal static class Workspace
{
    /// <summary>
    /// Gets the application that has focus, or null when macOS reports none.
    /// </summary>
    public static RunningApplication? GetFrontmostApplication()
    {
        // The callers run on threads without an autorelease pool, where the returned objects would leak.
        var pool = ObjectiveC.PushAutoreleasePool();
        try
        {
            var workspace = ObjectiveC.Send(ObjectiveC.GetClass("NSWorkspace"), ObjectiveC.GetSelector("sharedWorkspace"));
            var application = ObjectiveC.Send(workspace, ObjectiveC.GetSelector("frontmostApplication"));
            if (application == 0)
            {
                return null;
            }

            var processId = ObjectiveC.SendInt(application, ObjectiveC.GetSelector("processIdentifier"));
            var bundleId = ObjectiveC.Send(application, ObjectiveC.GetSelector("bundleIdentifier"));
            var utf8 = bundleId == 0 ? 0 : ObjectiveC.Send(bundleId, ObjectiveC.GetSelector("UTF8String"));
            return new RunningApplication(processId, Marshal.PtrToStringUTF8(utf8));
        }
        finally
        {
            ObjectiveC.PopAutoreleasePool(pool);
        }
    }

    /// <summary>
    /// Gives the focus to an application. Does nothing when it is no longer running.
    /// </summary>
    /// <param name="processId">The application's process id.</param>
    public static void Activate(int processId)
    {
        var pool = ObjectiveC.PushAutoreleasePool();
        try
        {
            var application = ObjectiveC.Send(ObjectiveC.GetClass("NSRunningApplication"), ObjectiveC.GetSelector("runningApplicationWithProcessIdentifier:"), processId);
            if (application != 0)
            {
                ObjectiveC.Send(application, ObjectiveC.GetSelector("activateWithOptions:"), (nint)0);
            }
        }
        finally
        {
            ObjectiveC.PopAutoreleasePool(pool);
        }
    }
}
