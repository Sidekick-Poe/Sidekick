namespace Sidekick.Game.Ninja;

public class NinjaExchangeItem
{
    public bool Active { get; init; }

    public required string DetailsId { get; init; }

    public required string Type { get; init; }

    public string? Url { get; init; }

    public string? Name { get; init; }

    public string? TradeId { get; init; }

    public override string ToString()
    {
        return DetailsId;
    }
}
