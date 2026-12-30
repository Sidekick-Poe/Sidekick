namespace Sidekick.Common.Platform.Input;

/// <summary>
/// Prepares simulated keys for the platform. On Windows and macOS they are sent unchanged; on Linux the modifiers the user still
/// holds are left out of them, and so are hotkeys the desktop blocks.
/// </summary>
public interface IHotkeyBlocker
{
    /// <summary>
    /// Leaves the modifiers the user still holds out of the keys about to be simulated, so simulating them doesn't
    /// release the user's keys. Called by the input provider.
    /// </summary>
    /// <param name="keyStrokes">The keys about to be simulated.</param>
    /// <returns>The keys to simulate.</returns>
    IReadOnlyCollection<string> RemoveHeldModifiers(IReadOnlyCollection<string> keyStrokes);
}
