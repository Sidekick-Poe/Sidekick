using System.Runtime.Versioning;
using Sidekick.Common.Platform.Input;

namespace Sidekick.Common.Platform.MacOS;

/// <summary>
/// Does nothing: on macOS, simulated keys are sent unchanged and the global hook blocks hotkeys.
/// </summary>
[SupportedOSPlatform(PlatformNames.MacOS)]
public class MacOSHotkeyBlocker : IHotkeyBlocker
{
    /// <inheritdoc/>
    public IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes) => keyStrokes;
}
