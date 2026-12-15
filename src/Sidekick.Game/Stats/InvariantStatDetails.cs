namespace Sidekick.Game.Stats;

public class InvariantStatDetails
{
    public List<string> IgnoreIds { get; init; } = [];

    public List<string> LogbookBossIds { get; init; } = [];

    public List<string> LogbookFactionIds { get; init; } = [];

    public List<string> IncursionRoomIds { get; init; } = [];

    public List<string> FireWeaponDamageIds { get; init; } = [];

    public List<string> ColdWeaponDamageIds { get; init; } = [];

    public List<string> LightningWeaponDamageIds { get; init; } = [];
}
