using System.Globalization;
using System.Runtime.Versioning;
using SharpHook.Data;
using Sidekick.Common.Platform.Linux.X11;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Picks the backend SharpHook uses for the keyboard and mouse hooks on Linux. SharpHook 8 uses libinput on Wayland,
/// which needs read access to /dev/input and write access to /dev/uinput, so hotkeys only worked as root or with that
/// access. XRecord goes through XWayland like before SharpHook 8. While a native Wayland window has focus (like a game in
/// Proton's Wayland mode), it only sees what the desktop passes to X11 apps (on KDE by default: key combos, F-keys and
/// Esc, not Space, mouse clicks or the wheel), so users who have that access can use libinput instead.
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so <see cref="FromEnvironment"/>, <see cref="Resolve"/> and
/// <see cref="IsKeyboard"/> can be tested on the Windows CI; <see cref="Initialize"/> is marked because it calls libc.
/// </summary>
public static class LinuxHookMode
{
    /// <summary>
    /// The environment variable that keeps SharpHook's libinput backend when set to "libinput".
    /// </summary>
    public const string EnvironmentVariable = "SIDEKICK_LINUX_INPUT";

    /// <summary>
    /// Gets the mode picked by <see cref="Initialize"/> at startup.
    /// </summary>
    public static LinuxMode Mode { get; private set; } = LinuxMode.XRecord;

    /// <summary>
    /// Gets a value indicating whether libinput was asked for but can't be used, so <see cref="Mode"/> is XRecord.
    /// </summary>
    public static bool IsLibinputUnusable { get; private set; }

    /// <summary>
    /// Gets the SharpHook mode for the value of <see cref="EnvironmentVariable"/>.
    /// </summary>
    /// <param name="value">The value of the environment variable, or null when it isn't set.</param>
    /// <returns>SharpHook's own default for "libinput", which picks libinput on Wayland; XRecord otherwise.</returns>
    public static LinuxMode FromEnvironment(string? value) =>
        string.Equals(value, "libinput", StringComparison.OrdinalIgnoreCase) ? LinuxMode.AutoXRecord : LinuxMode.XRecord;

    /// <summary>
    /// Keeps libinput only when it can work. Without a readable keyboard it sees no hotkeys (on KDE they don't reach the
    /// game either), and without /dev/uinput it can't send the keys that copy the item or type chat commands. On X11,
    /// SharpHook's default picks XRecord anyway.
    /// </summary>
    /// <param name="requested">The mode from <see cref="FromEnvironment"/>.</param>
    /// <param name="canUseInputDevices">Checks the access, only called when libinput was asked for.</param>
    public static LinuxMode Resolve(LinuxMode requested, Func<bool> canUseInputDevices) =>
        requested == LinuxMode.AutoXRecord && !canUseInputDevices() ? LinuxMode.XRecord : requested;

    /// <summary>
    /// Tells a keyboard from the other input devices by the key bitmap in
    /// /sys/class/input/event*/device/capabilities/key, like udev does: it has every key from Esc to S (codes 1 to 31),
    /// which the last word of the bitmap holds. Mice, gamepads and the power button don't.
    /// </summary>
    public static bool IsKeyboard(string capabilities)
    {
        var words = capabilities.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return words.Length > 0
               && ulong.TryParse(words[^1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var keys)
               && (keys & 0xFFFFFFFE) == 0xFFFFFFFE;
    }

    /// <summary>
    /// Picks the mode from <see cref="EnvironmentVariable"/> and the user's access to the input devices.
    /// </summary>
    [SupportedOSPlatform(PlatformNames.Linux)]
    public static LinuxMode Initialize()
    {
        var requested = FromEnvironment(Environment.GetEnvironmentVariable(EnvironmentVariable));
        Mode = Resolve(requested, CanUseInputDevices);
        IsLibinputUnusable = Mode != requested;
        return Mode;
    }

    /// <summary>
    /// Checks the access with <c>access()</c>, which also sees what the desktop session grants, without opening a keyboard.
    /// </summary>
    [SupportedOSPlatform(PlatformNames.Linux)]
    private static bool CanUseInputDevices()
    {
        if (Libc.access("/dev/uinput", Libc.W_OK) != 0)
        {
            return false;
        }

        try
        {
            return Directory.EnumerateDirectories("/sys/class/input", "event*").Any(IsReadableKeyboard);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>
    /// Skips a device that can't be read, like one unplugged during the check, so it doesn't hide the other keyboards.
    /// </summary>
    [SupportedOSPlatform(PlatformNames.Linux)]
    private static bool IsReadableKeyboard(string directory)
    {
        try
        {
            return IsKeyboard(File.ReadAllText(Path.Combine(directory, "device/capabilities/key")))
                   && Libc.access(Path.Combine("/dev/input", Path.GetFileName(directory)), Libc.R_OK) == 0;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
