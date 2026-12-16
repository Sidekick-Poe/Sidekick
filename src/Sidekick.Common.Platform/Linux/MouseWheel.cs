using System.Buffers.Binary;
using System.Globalization;

namespace Sidekick.Common.Platform.Linux;

/// <summary>
/// Finds the wheel clicks in the events Linux reports for a mouse in /dev/input.
/// </summary>
/// <remarks>
/// Not marked with <c>[SupportedOSPlatform]</c> on purpose, so it can be tested on the Windows CI.
/// </remarks>
public static class MouseWheel
{
    /// <summary>
    /// The size of an event: a time of 16 bytes, then the type, the code and the value.
    /// </summary>
    public const int EventSize = 24;

    private const int RelativeType = 2;

    /// <summary>
    /// Changes by 1 per click. High-resolution wheels report the parts of a click under another code.
    /// </summary>
    private const int WheelCode = 8;

    /// <summary>
    /// Returns whether a device has a wheel.
    /// </summary>
    /// <param name="capabilities">The relative axes of the device, as hexadecimal numbers with the lowest bits last.</param>
    public static bool IsSupported(string capabilities) =>
        ulong.TryParse(capabilities.Trim().Split(' ')[^1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var axes) && (axes & (1 << WheelCode)) != 0;

    /// <summary>
    /// Gets the number of clicks, positive when the wheel turns up and negative when it turns down.
    /// </summary>
    public static int GetClicks(ReadOnlySpan<byte> events)
    {
        var clicks = 0;
        for (; events.Length >= EventSize; events = events[EventSize..])
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(events[16..]) == RelativeType && BinaryPrimitives.ReadUInt16LittleEndian(events[18..]) == WheelCode)
            {
                clicks += BinaryPrimitives.ReadInt32LittleEndian(events[20..]);
            }
        }

        return clicks;
    }
}
