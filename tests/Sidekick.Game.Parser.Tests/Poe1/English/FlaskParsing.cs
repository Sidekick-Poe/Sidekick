using Sidekick.Game.ItemClasses;
using Sidekick.Game.Parser.Items;
using Sidekick.Game.Parser.Stats;
using Xunit;
namespace Sidekick.Game.Parser.Tests.Poe1.English;

[Collection(Collections.Poe1EnglishFixture)]
public class FlaskParsing(Poe1EnglishFixture fixture)
{
    private readonly ItemParser parser = fixture.Parser;

    [Fact]
    public void SanctifiedManaFlaskofStaunching()
    {
        var actual = parser.ParseItem(@"Item Class: Mana Flasks
Rarity: Magic
Sanctified Mana Flask of Staunching
--------
Quality: +7% (augmented)
Recovers 1177 (augmented) Mana over 6.50 Seconds
Consumes 7 of 35 Charges on use
Currently has 0 Charges
--------
Requirements:
Level: 50
--------
Item Level: 72
--------
Grants Immunity to Bleeding for 4 seconds if used while Bleeding
Grants Immunity to Corrupted Blood for 4 seconds if used while affected by Corrupted Blood
--------
Right click to drink. Can only hold charges while in belt. Refills as you kill monsters.
");

        Assert.Equal(ItemClass.Flask, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Sanctified Mana Flask", actual.TradeItem?.Type);
        Assert.Equal(7, actual.Properties.Quality);
        Assert.Equal(50, actual.Properties.RequiresLevel);
        Assert.Equal(72, actual.Properties.ItemLevel);
        Assert.Contains(nameof(ItemProperties.Quality), actual.Properties.AugmentedProperties);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Grants Immunity to Bleeding for 4 seconds if used while Bleeding\nGrants Immunity to Corrupted Blood for 4 seconds if used while affected by Corrupted Blood");
    }

    [Fact]
    public void HallowedLifeFlask()
    {
        var actual = parser.ParseItem(@"Item Class: Life Flasks
Rarity: Normal
Hallowed Life Flask
--------
Recovers 1990 Life over 8 Seconds
Consumes 10 of 30 Charges on use
Currently has 0 Charges
--------
Requirements:
Level: 42
--------
Item Level: 42
--------
Right click to drink. Can only hold charges while in belt. Refills as you kill monsters.
");

        Assert.Equal(ItemClass.Flask, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Normal, actual.Properties.Rarity);
        Assert.Equal("Hallowed Life Flask", actual.TradeItem?.Type);
        Assert.Equal(42, actual.Properties.RequiresLevel);
        Assert.Equal(42, actual.Properties.ItemLevel);
    }

    [Fact]
    public void SuperiorSacredHybridFlask()
    {
        var actual = parser.ParseItem(@"Item Class: Hybrid Flasks
Rarity: Normal
Superior Sacred Hybrid Flask
--------
Quality: +13% (augmented)
Recovers 1627 (augmented) Life over 5 Seconds
Recovers 452 (augmented) Mana over 5 Seconds
Consumes 20 of 40 Charges on use
Currently has 0 Charges
--------
Requirements:
Level: 50
--------
Item Level: 76
--------
Right click to drink. Can only hold charges while in belt. Refills as you kill monsters.
");

        Assert.Equal(ItemClass.Flask, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Normal, actual.Properties.Rarity);
        Assert.Equal("Sacred Hybrid Flask", actual.TradeItem?.Type);
        Assert.Equal(13, actual.Properties.Quality);
        Assert.Equal(50, actual.Properties.RequiresLevel);
        Assert.Equal(76, actual.Properties.ItemLevel);
    }

    [Fact]
    public void PoisonberryTincture()
    {
        var actual = parser.ParseItem(@"Item Class: Tinctures
Rarity: Normal
Poisonberry Tincture
--------
Inflicts Mana Burn every 0.70 Seconds
6 Second Cooldown when Deactivated
--------
Requirements:
Level: 45
--------
Item Level: 82
--------
20% chance to Poison with Melee Weapons (implicit)
70% increased Damage with Poison from Melee Weapons (implicit)
--------
Right click to activate. Only one Tincture in your belt can be active at a time. Mana Burn causes you to lose 1% of your maximum Mana per stack per second. Can be deactivated manually, or will automatically deactivate when you reach 0 Mana.
");

        Assert.Equal(ItemClass.Tincture, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Normal, actual.Properties.Rarity);
        Assert.Equal("Poisonberry Tincture", actual.TradeItem?.Type);
        Assert.Equal(45, actual.Properties.RequiresLevel);
        Assert.Equal(82, actual.Properties.ItemLevel);
    }

    [Fact]
    public void FlagellantsBismuthFlaskoftheRabbit()
    {
        var actual = parser.ParseItem(@"Item Class: Utility Flasks
Rarity: Magic
Flagellant's Bismuth Flask of the Rabbit
--------
Lasts 8.50 Seconds
Consumes 15 of 40 Charges on use
Currently has 0 Charges
+35% to all Elemental Resistances
--------
Requirements:
Level: 64
--------
Item Level: 84
--------
Gain 3 Charges when you are Hit by an Enemy
40% reduced Effect of Chill on you during Effect
41% reduced Freeze Duration on you during Effect
--------
Right click to drink. Can only hold charges while in belt. Refills as you kill monsters.");

        Assert.Equal(ItemClass.Flask, actual.ItemClass?.Type);
        Assert.Equal(Rarity.Magic, actual.Properties.Rarity);
        Assert.Equal("Bismuth Flask", actual.TradeItem?.Type);
        Assert.Equal(64, actual.Properties.RequiresLevel);
        Assert.Equal(84, actual.Properties.ItemLevel);

        fixture.AssertHasStat(actual, StatCategory.Explicit, "Gain # Charge when you are Hit by an Enemy", 3);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% reduced Effect of Chill on you during Effect", -40);
        fixture.AssertHasStat(actual, StatCategory.Explicit, "#% increased Freeze Duration on you during Effect", -41);
    }
}
