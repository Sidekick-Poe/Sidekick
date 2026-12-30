using System.Text.Json.Serialization;
using Sidekick.Game.Enums;
namespace Sidekick.Game.Parser.Trade.Requests.Filters;

public class StatFilterGroup
{
    [JsonIgnore]
    public StatType Type { get; set; } = StatType.And;

    [JsonPropertyName("type")]
    public string? TypeAsString => Type.GetValueAttribute();

    public List<StatFilters> Filters { get; set; } = [];

    public StatFilterValue? Value { get; set; }
}
