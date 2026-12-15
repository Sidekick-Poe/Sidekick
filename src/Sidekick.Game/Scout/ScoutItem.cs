namespace Sidekick.Game.Scout;

public class ScoutItem
{
    public required int ItemId { get; init; }

    public string? CategoryApiId { get; init; }

    public string? Type { get; init; }

    public string? Text { get; init; }

    public string? Name { get; init; }

    public string? ApiId { get; init; }

    public string? BaseItemTypeId { get; init; }

    public string? IconUrl { get; init; }

    public bool IsCurrency { get; init; }

    public override string ToString() => Text ?? Name ?? Type ?? "";
}