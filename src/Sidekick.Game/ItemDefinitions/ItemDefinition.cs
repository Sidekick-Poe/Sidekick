using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Sidekick.Game.BaseItems;
using Sidekick.Game.Ninja;
using Sidekick.Game.Scout;

namespace Sidekick.Game.ItemDefinitions;

public class ItemDefinition
{
    public List<string>? UniqueIds { get; set; }

    public List<string>? BaseItemIds { get; set; }

    [JsonPropertyName("ninjaExchange")]
    public List<string>? NinjaExchangeItemIds { get; set; }

    [JsonPropertyName("ninjaStash")]
    public List<string>? NinjaStashItemIds { get; set; }

    [JsonPropertyName("scout")]
    public List<int>? ScoutItemIds { get; set; }

    public string? TradeStaticId { get; set; }

    public required string Name { get; init; }

    public string? Image { get; set; }

    public List<TradeItem>? TradeItems { get; init; }

    [JsonIgnore]
    public Regex? NamePattern { get; set; }

    [JsonPropertyName("namePattern")]
    public string? NamePatternValue
    {
        get { return NamePattern?.ToString(); }
        set { NamePattern = value == null ? null : new Regex(value); }
    }

    [JsonIgnore]
    public Regex? TypePattern { get; set; }

    [JsonPropertyName("typePattern")]
    public string? TypePatternValue
    {
        get { return TypePattern?.ToString(); }
        set { TypePattern = value == null ? null : new Regex(value); }
    }

    [JsonIgnore]
    public bool IsUnique => (UniqueIds?.Any() ?? false) || (TradeItems?.Any(x=>x.IsUnique) ?? false);

    [JsonIgnore]
    public List<BaseItemDefinition> BaseItems { get; set; } = [];

    [JsonIgnore]
    public List<NinjaExchangeItem>? NinjaExchangeItems { get; set; }

    [JsonIgnore]
    public List<NinjaStashItem>? NinjaStashItems { get; set; }

    [JsonIgnore]
    public List<ScoutItem>? ScoutItems { get; set; }

    [JsonIgnore]
    public bool SupportsTrade
    {
        get
        {
            if (NinjaStashItems != null && NinjaStashItems.Any()) return true;
            if (NinjaExchangeItems != null && NinjaExchangeItems.Any()) return false;
            if (ScoutItems != null && ScoutItems.All(x => x.IsCurrency)) return false;

            return true;
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Name;
    }
}