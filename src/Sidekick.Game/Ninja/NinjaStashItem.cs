using System.Text.Json.Serialization;

namespace Sidekick.Game.Ninja;

public class NinjaStashItem
{
    public bool Active { get; init; }

    public required string DetailsId { get; init; }

    public required string Type { get; init; }

    public string? Url { get; init; }

    public string? Name { get; init; }

    public string? BaseType { get; init; }

    [JsonIgnore]
    public bool Foulborn => Name?.StartsWith("Foulborn ", StringComparison.InvariantCultureIgnoreCase) ?? false;

    [JsonIgnore]
    public bool Blighted => Name?.StartsWith("Blighted ", StringComparison.InvariantCultureIgnoreCase) ?? false;

    [JsonIgnore]
    public bool BlightRavaged => Name?.StartsWith("Blight-ravaged ", StringComparison.InvariantCultureIgnoreCase) ?? false;

    public bool? Corrupted { get; init; }

    public int? GemLevel { get; init; }

    public int? GemQuality { get; init; }

    public int? Links { get; init; }

    public int? ItemLevel { get; init; }

    public int? MapTier { get; set; }

    public string? Variant { get; init; }

    public List<NinjaStashItemStat>? Stats { get; set; }

    public override string ToString()
    {
        return DetailsId;
    }
}