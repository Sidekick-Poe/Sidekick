using Sidekick.Game.Leagues;
namespace Sidekick.Apis.Poe.Account.Leagues.Models;

public class LeagueDto
{
    public required string Id { get; set; }
    public string? Name { get; set; }
    public LeagueRealm Realm { get; set; }
}
