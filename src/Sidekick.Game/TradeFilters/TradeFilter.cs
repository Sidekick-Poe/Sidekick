namespace Sidekick.Game.TradeFilters;

public class TradeFilter
{
    public string? Id { get; set; }
    public string? Text { get; set; }

    public List<TradeFilterOption>? Options { get; set; }
}
