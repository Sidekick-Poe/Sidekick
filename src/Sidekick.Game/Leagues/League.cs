using System.Text.Json.Serialization;
using Sidekick.Game.Enums;

namespace Sidekick.Game.Leagues;

public class League
{
    public GameType Game { get; init; }

    public required string Id { get; init; }

    /// <summary>
    /// The PoE 2 Taiwan trade ID. Omitted from serialization so it does not affect the league setup hash.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
    public string? TaiwanTradeId { get; init; }

    public required string Text { get; init; }

    public ScoutLeague? ScoutLeague { get; init; }

    public LeagueRealm Realm { get; init; }

    [JsonIgnore]
    public string Value => $"{Game.GetValueAttribute()}.{Id}";

    public override string ToString()
    {
        return Value;
    }
}