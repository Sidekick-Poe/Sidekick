namespace Sidekick.Game.TradeFilters;

public class TradeFilterCategory
{
    public required string Id { get; set; }
    public required string Title { get; set; }

    public List<TradeFilter> Filters { get; set; } = [];
}
