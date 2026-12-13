namespace Sidekick.Game.Texts;

public class GameText
{
    #region ModDescription

    [TextValue("ModDescriptionLineImplicit")]
    public string ModDescriptionImplicit { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineEnchantmentImplicit")]
    public string ModDescriptionEnchantment { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineCorruptedImplicit")]
    public string ModDescriptionCorrupted { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineGreatTangleImplicit")]
    public string ModDescriptionEaterOfWorlds { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineCleansingFireImplicit")]
    public string ModDescriptionSearingExarch { get; set; } = string.Empty;
    [TextValue("ModDescriptionLinePrefix")]
    public string ModDescriptionPrefix { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineSuffix")]
    public string ModDescriptionSuffix { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineCrafted")]
    public string ModDescriptionCrafted { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineFractured")]
    public string ModDescriptionFractured { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineDesecrated")]
    public string ModDescriptionDesecrated { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineUnique")]
    public string ModDescriptionUnique { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineVaalUnique")]
    public string ModDescriptionVaalUnique { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineHellscape")]
    public string ModDescriptionScourge { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineBrequelMutated")]
    public string ModDescriptionFoulborn { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineDivergentImplicit")]
    public string ModDescriptionVestigial { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineTier")]
    public string ModDescriptionTier { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineRank")]
    public string ModDescriptionRank { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineLevel")]
    public string ModDescriptionLevel { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineTierLevel")]
    public string ModDescriptionTierLevel { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineRankLevel")]
    public string ModDescriptionRankLevel { get; set; } = string.Empty;
    [TextValue("ModDescriptionLineRareOnly")]
    public string ModDescriptionRareOnly { get; set; } = string.Empty;
    [TextValue("DescriptionLabelFixedValueStat")]
    public string ModDescriptionUnscalableValue { get; set; } = string.Empty;
    [TextValue("ItemDescriptionIncursionAccessibleRooms")]
    public string ModDescriptionIncursionOpenedRooms { get; set; } = string.Empty;
    [TextValue("ItemDescriptionIncursionInaccessibleRooms")]
    public string ModDescriptionIncursionClosedRooms { get; set; } = string.Empty;

    #endregion

    #region ItemProperty

    [TextValue("ItemDisplayStringClass")]
    public string ItemPropertyItemClass { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringItemLevel")]
    public string ItemPropertyItemLevel { get; set; } = string.Empty;
    [TextValue("Quality")]
    public string ItemPropertyQuality { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringSockets")]
    public string ItemPropertySockets { get; set; } = string.Empty;

    [TextValue("ItemDisplayStringRarity")]
    public string ItemPropertyRarity { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringMagic")]
    public string ItemPropertyRarityMagic { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringRare")]
    public string ItemPropertyRarityRare { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringUnique")]
    public string ItemPropertyRarityUnique { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringGem")]
    public string ItemPropertyRarityGem { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringCurrency")]
    public string ItemPropertyRarityCurrency { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringNormal")]
    public string ItemPropertyRarityNormal { get; set; } = string.Empty;
    [TextValue("ItemDisplayStringDivinationCard")]
    public string ItemPropertyRarityDivinationCard { get; set; } = string.Empty;

    [TextValue("MapKeyWorldArea")]
    public string ItemPropertyMapArea { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapTier")]
    public string ItemPropertyMapTier { get; set; } = string.Empty;
    [TextValue("ItemDisplayItemisedAreaLevel")]
    public string ItemPropertyAreaLevel { get; set; } = string.Empty;
    [TextValue("NumberOfPortalsPerWaystone")]
    public string ItemPropertyRevivesAvailable { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapMonsterEffectiveness")]
    public string ItemPropertyMonsterEffectiveness { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapItemRarity")]
    [TextValue("ItemDisplayMapRarityIncrease")]
    public string ItemPropertyItemRarity { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapQuantityIncrease")]
    public string ItemPropertyItemQuantity { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapPack")]
    [TextValue("ItemDisplayMapPackSizeIncrease")]
    public string ItemPropertyPackSize { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapWaystoneDropChance")]
    public string ItemPropertyWaystoneDropChance { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapMagicMonsterQuantityBonus")]
    public string ItemPropertyMagicMonsters { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapRareMonsterQuantityBonus")]
    public string ItemPropertyRareMonsters { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapMonsterRarity")]
    public string ItemPropertyMonsterRarity { get; set; } = string.Empty;
    [TextValue("UltimatumItemisedTrialReward")]
    public string ItemPropertyReward { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapMapDropBonus")]
    public string ItemPropertyMoreMaps { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapScarabDropBonus")]
    public string ItemPropertyMoreThreads { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapCurrencyDropBonus")]
    public string ItemPropertyMoreCurrency { get; set; } = string.Empty;
    [TextValue("ItemDisplayMapDivinationCardDropBonus")]
    public string ItemPropertyMoreCards { get; set; } = string.Empty;

    [TextValue("ItemDisplayArmourArmour")]
    public string ItemPropertyArmour { get; set; } = string.Empty;
    [TextValue("ItemDisplayArmourEvasionRating")]
    public string ItemPropertyEvasionRating { get; set; } = string.Empty;
    [TextValue("ItemDisplayArmourEnergyShield")]
    public string ItemPropertyEnergyShield { get; set; } = string.Empty;
    [TextValue("ItemDisplayArmourWard")]
    public string ItemPropertyRunicWard { get; set; } = string.Empty;
    [TextValue("ItemDisplayShieldBlockChance")]
    public string ItemPropertyBlockChance { get; set; } = string.Empty;
    [TextValue("ItemDisplaySpiritValue")]
    public string ItemPropertySpirit { get; set; } = string.Empty;
    [TextValue("ZanaInfluencedItem")]
    public string ItemPropertyMemoryStrands { get; set; } = string.Empty;

    [TextValue("ItemDisplayWeaponAttacksPerSecond")]
    public string ItemPropertyAttacksPerSecond { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponCriticalStrikeChance")]
    public string ItemPropertyCriticalStrikeChance { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponChaosDamage")]
    public string ItemPropertyChaosDamage { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponElementalDamage")]
    public string ItemPropertyElementalDamage { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponPhysicalDamage")]
    public string ItemPropertyPhysicalDamage { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponFireDamage", GameType.Poe2)]
    public string ItemPropertyFireDamage { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponLightningDamage", GameType.Poe2)]
    public string ItemPropertyLightningDamage { get; set; } = string.Empty;
    [TextValue("ItemDisplayWeaponColdDamage", GameType.Poe2)]
    public string ItemPropertyColdDamage { get; set; } = string.Empty;

    [TextValue("ItemPopupRequirements")]
    public string ItemPropertyRequirements { get; set; } = string.Empty;
    [TextValue("ItemRequirementsLabel")]
    public string ItemPropertyRequires { get; set; } = string.Empty;
    [TextValue("Level")]
    public string ItemPropertyLevel { get; set; } = string.Empty;
    [TextValue("Strength")]
    public string ItemPropertyStrength { get; set; } = string.Empty;
    [TextValue("Dexterity")]
    public string ItemPropertyDexterity { get; set; } = string.Empty;
    [TextValue("Intelligence")]
    public string ItemPropertyIntelligence { get; set; } = string.Empty;
    [TextValue("StrengthShort")]
    public string ItemPropertyStrengthShort { get; set; } = string.Empty;
    [TextValue("DexterityShort")]
    public string ItemPropertyDexterityShort { get; set; } = string.Empty;
    [TextValue("IntelligenceShort")]
    public string ItemPropertyIntelligenceShort { get; set; } = string.Empty;

    [TextValue("ItemPopupSplit")]
    public string ItemPropertySplit { get; set; } = string.Empty;
    [TextValue("ItemPopupCorrupted")]
    public string ItemPropertyCorrupted { get; set; } = string.Empty;
    [TextValue("ItemPopupDoubleCorrupted")]
    public string ItemPropertyTwiceCorrupted { get; set; } = string.Empty;
    [TextValue("ItemPopupMirrored")]
    public string ItemPropertyMirrored { get; set; } = string.Empty;
    [TextValue("ItemPopupUnidentified")]
    public string ItemPropertyUnidentified { get; set; } = string.Empty;

    [TextValue("ItemDisplayHeistBlueprintWings")]
    public string ItemPropertyHeistWings { get; set; } = string.Empty;
    [TextValue("ItemDisplayHeistBlueprintEscapeRooms")]
    public string ItemPropertyHeistRoutes { get; set; } = string.Empty;
    [TextValue("ItemDisplayHeistBlueprintRewardRooms")]
    public string ItemPropertyHeistRooms { get; set; } = string.Empty;

    #endregion

    #region Item

    [TextValue("MutatedUniqueName")]
    public string ItemFoulborn { get; set; } = string.Empty;

    [TextValue("QualityItem")]
    public string ItemSuperior { get; set; } = string.Empty;
    [TextValue("SynthesisedItem")]
    public string ItemSynthesised { get; set; } = string.Empty;
    [TextValue("DivergentItem")]
    public string ItemVestigial { get; set; } = string.Empty;
    [TextValue("InfectedMap")]
    public string ItemBlighted { get; set; } = string.Empty;
    [TextValue("UberInfectedMap")]
    public string ItemBlightRavaged { get; set; } = string.Empty;

    [TextValue("ItemPopupCannotUseItem")]
    public string ItemUnusable { get; set; } = string.Empty;

    #endregion

    #region Influence

    [TextValue("ItemPopupShaperItem")]
    public string InfluenceShaper { get; set; } = string.Empty;
    [TextValue("ItemPopupElderItem")]
    public string InfluenceElder { get; set; } = string.Empty;
    [TextValue("ItemPopupCrusaderItem")]
    public string InfluenceCrusader { get; set; } = string.Empty;
    [TextValue("ItemPopupRedeemerItem")]
    public string InfluenceRedeemer { get; set; } = string.Empty;
    [TextValue("ItemPopupHunterItem")]
    public string InfluenceHunter { get; set; } = string.Empty;
    [TextValue("ItemPopupWarlordItem")]
    public string InfluenceWarlord { get; set; } = string.Empty;
    [TextValue("ItemPopupSearingExarchItem")]
    public string InfluenceSearingExarch { get; set; } = string.Empty;
    [TextValue("ItemPopupEaterofWorldsItem")]
    public string InfluenceEaterOfWorlds { get; set; } = string.Empty;

    #endregion

    #region Trade

    [TextValue("SortMethodBaseType")]
    public string TradeBaseType { get; set; } = string.Empty;
    [TextValue("ETradeMarketItemPDPSPrefixLabel")]
    public string TradePhysicalDps { get; set; } = string.Empty;
    [TextValue("ETradeMarketItemEDPSPrefixLabel")]
    public string TradeElementalDps { get; set; } = string.Empty;
    [TextValue("ETradeMarketItemDPSPrefixLabel")]
    public string TradeDps { get; set; } = string.Empty;

    #endregion
}