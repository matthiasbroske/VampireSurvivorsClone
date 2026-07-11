using System.Linq;
using NUnit.Framework;
using UnityEditor.Localization;
using UnityEngine.Localization.Tables;

// Guards the contract between hardcoded localization keys in code and the string table assets.
public class LocalizationTablesTests
{
    private static readonly string[] ExpectedStringCollections =
    {
        "Ability Text", "Character Text", "Game Text", "UI Text", "Upgradeable Values",
    };

    private static readonly string[] ExpectedLocales = { "en", "zh", "zh-Hant" };

    // Every key UpgradeableValues.cs fetches at runtime via GetLocalizedString("Upgradeable Values", ...).
    private static readonly string[] UpgradeableValueKeys =
    {
        "Damage", "Damage Rate", "Weapon Cooldown", "Recovery Cooldown", "Duration",
        "AOE", "Knockback", "Projectile Speed", "Recovery Chance", "Bleed Damage",
        "Bleed Rate", "Bleed Duration", "Movement Speed", "Rotation Speed",
        "Projectile Count", "Recovery", "Armor",
    };

    [Test]
    public void AllExpectedStringTableCollectionsExist()
    {
        var names = LocalizationEditorSettings.GetStringTableCollections()
            .Select(c => c.TableCollectionName).ToArray();
        foreach (string expected in ExpectedStringCollections)
            Assert.That(names, Does.Contain(expected));
    }

    [Test]
    public void EveryStringCollection_HasTablesForAllThreeLocales()
    {
        foreach (var collection in LocalizationEditorSettings.GetStringTableCollections())
        {
            var localeCodes = collection.StringTables.Select(t => t.LocaleIdentifier.Code).ToArray();
            foreach (string locale in ExpectedLocales)
                Assert.That(localeCodes, Does.Contain(locale),
                    $"collection '{collection.TableCollectionName}' is missing locale '{locale}'");
        }
    }

    [Test]
    public void UpgradeableValuesTable_ContainsEveryKeyUsedByCode()
    {
        var collection = LocalizationEditorSettings.GetStringTableCollection("Upgradeable Values");
        Assert.That(collection, Is.Not.Null);

        var sharedKeys = collection.SharedData.Entries.Select(e => e.Key).ToArray();
        foreach (string key in UpgradeableValueKeys)
            Assert.That(sharedKeys, Does.Contain(key), $"missing shared entry '{key}'");
    }

    [Test]
    public void FontAssetTable_MapsAllThreeLocales()
    {
        var fonts = LocalizationEditorSettings.GetAssetTableCollection("Fonts");
        Assert.That(fonts, Is.Not.Null);

        var localeCodes = fonts.AssetTables.Select(t => t.LocaleIdentifier.Code).ToArray();
        foreach (string locale in ExpectedLocales)
            Assert.That(localeCodes, Does.Contain(locale), $"font table missing locale '{locale}'");
    }
}
