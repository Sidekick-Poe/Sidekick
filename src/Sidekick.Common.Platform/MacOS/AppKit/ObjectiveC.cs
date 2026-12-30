using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Sidekick.Common.Platform.MacOS.AppKit;

/// <summary>
/// P/Invoke wrappers for the Objective-C runtime, which is how AppKit is called without native code of our own.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
internal static class ObjectiveC
{
    private const string LibObjC = "/usr/lib/libobjc.dylib";

    static ObjectiveC()
    {
        // The AppKit classes can only be found once the framework is loaded, which the tests don't do otherwise.
        NativeLibrary.Load("/System/Library/Frameworks/AppKit.framework/AppKit");
    }

    [DllImport(LibObjC, EntryPoint = "objc_getClass")]
    public static extern nint GetClass(string name);

    [DllImport(LibObjC, EntryPoint = "sel_registerName")]
    public static extern nint GetSelector(string name);

    [DllImport(LibObjC, EntryPoint = "objc_autoreleasePoolPush")]
    public static extern nint PushAutoreleasePool();

    [DllImport(LibObjC, EntryPoint = "objc_autoreleasePoolPop")]
    public static extern void PopAutoreleasePool(nint pool);

    [DllImport(LibObjC, EntryPoint = "objc_msgSend")]
    public static extern nint Send(nint receiver, nint selector);

    [DllImport(LibObjC, EntryPoint = "objc_msgSend")]
    public static extern nint Send(nint receiver, nint selector, nint argument);

    [DllImport(LibObjC, EntryPoint = "objc_msgSend")]
    public static extern nint Send(nint receiver, nint selector, int argument);

    [DllImport(LibObjC, EntryPoint = "objc_msgSend")]
    public static extern int SendInt(nint receiver, nint selector);
}
