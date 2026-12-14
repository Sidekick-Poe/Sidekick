using SharpHook.Data;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Picks the backend SharpHook uses for the keyboard and mouse hooks on Linux. SharpHook 8 uses libinput on Wayland,
/// which needs read access to /dev/input and write access to /dev/uinput, so hotkeys only worked as root or with that
/// access. XRecord goes through XWayland like before SharpHook 8. While a native Wayland window has focus (like a game in
/// Proton's Wayland mode), it only sees what the desktop passes to X11 apps (on KDE by default: key combos, F-keys and
/// Esc, not Space, mouse clicks or the wheel), so users who have that access can use libinput instead.
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so <see cref="FromEnvironment"/> can be tested on the Windows CI.
/// </summary>
public static class LinuxHookMode
{
    /// <summary>
    /// The environment variable that keeps SharpHook's libinput backend when set to "libinput".
    /// </summary>
    public const string EnvironmentVariable = "SIDEKICK_LINUX_INPUT";

    /// <summary>
    /// Gets the SharpHook mode for the value of <see cref="EnvironmentVariable"/>.
    /// </summary>
    /// <param name="value">The value of the environment variable, or null when it isn't set.</param>
    /// <returns>SharpHook's own default for "libinput", which picks libinput on Wayland; XRecord otherwise.</returns>
    public static LinuxMode FromEnvironment(string? value) =>
        string.Equals(value, "libinput", StringComparison.OrdinalIgnoreCase) ? LinuxMode.AutoXRecord : LinuxMode.XRecord;
}
