using System.Text.Json.Serialization;
namespace Sidekick.Game.Parser.Trade.Requests.Filters;

public class TypeFilters
{
    public SearchFilterOption? Category { get; set; }

    public SearchFilterOption? Rarity { get; set; }

    [JsonPropertyName("ilvl")]
    public StatFilterValue? ItemLevel { get; set; }
    
    [JsonPropertyName("quality")]
    public StatFilterValue? Quality { get; set; }
}
