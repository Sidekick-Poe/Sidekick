namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Leaves the modifiers the user still holds for the hotkey out of simulated key strokes.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so <see cref="Remove"/> can be tested on the Windows CI.
/// </remarks>
public static class HeldModifiers
{
    private static readonly string[] Modifiers = ["Meta", "Ctrl", "Shift", "Alt"];

    /// <summary>
    /// A held modifier is only left out when every stroke uses it, since the held key applies to all of them.
    /// </summary>
    /// <param name="keyStrokes">The strokes about to be simulated, like "Ctrl+C".</param>
    /// <param name="heldModifiers">The modifiers the user holds, like "Ctrl".</param>
    public static IReadOnlyCollection<string> Remove(IReadOnlyCollection<string> keyStrokes, IReadOnlyCollection<string> heldModifiers)
    {
        var strokes = keyStrokes.Select(Split).ToList();
        var removed = heldModifiers.Where(modifier => strokes.All(stroke => stroke.Modifiers.Contains(modifier))).ToList();
        if (removed.Count == 0)
        {
            return keyStrokes;
        }

        return strokes.Select(stroke => string.Concat(stroke.Modifiers.Except(removed).Select(modifier => modifier + "+")) + stroke.Key).ToList();
    }

    /// <summary>
    /// The modifiers come first and the key name is the rest, which can itself contain a plus sign, like "Ctrl+Num+".
    /// </summary>
    private static (List<string> Modifiers, string Key) Split(string stroke)
    {
        var modifiers = new List<string>();
        var key = stroke;
        while (Modifiers.FirstOrDefault(modifier => key.Length > modifier.Length + 1 && key.StartsWith(modifier + "+", StringComparison.Ordinal)) is { } modifier)
        {
            modifiers.Add(modifier);
            key = key[(modifier.Length + 1)..];
        }

        return (modifiers, key);
    }
}
