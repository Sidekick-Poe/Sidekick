namespace Sidekick.Game.Parser.Items;

public class Influences
{
    public bool Crusader { get; set; }

    public bool Elder { get; set; }

    public bool Hunter { get; set; }

    public bool Redeemer { get; set; }

    public bool Shaper { get; set; }

    public bool Warlord { get; set; }

    /// <summary>
    /// Whether the item has Searing Exarch implicit modifiers.
    /// </summary>
    public bool SearingExarch { get; set; }

    /// <summary>
    /// Whether the item has Eater of Worlds implicit modifiers.
    /// </summary>
    public bool EaterOfWorlds { get; set; }
}
