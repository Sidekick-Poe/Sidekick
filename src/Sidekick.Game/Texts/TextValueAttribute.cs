namespace Sidekick.Game.Texts;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class TextValueAttribute(string key, GameType game = GameType.Unknown) : Attribute
{
    public string Key { get; } = key;
    public GameType Game { get; } = game;
}
