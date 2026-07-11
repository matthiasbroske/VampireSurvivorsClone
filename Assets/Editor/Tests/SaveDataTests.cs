using NUnit.Framework;
using UnityEngine;
using Vampire;

// EditMode tests share the developer's real PlayerPrefs store; every key touched here
// is backed up in SetUp and restored in TearDown.
public class SaveDataTests
{
    private const string CoinsKey = "Coins";
    private const string BlueprintAssetName = "__TestCharacterBlueprint";
    private const string OwnedKey = "CharacterOwned." + BlueprintAssetName;

    private bool _hadCoins;
    private int _savedCoins;
    private bool _hadOwned;
    private int _savedOwned;

    [SetUp]
    public void BackupPrefs()
    {
        _hadCoins = PlayerPrefs.HasKey(CoinsKey);
        _savedCoins = PlayerPrefs.GetInt(CoinsKey);
        _hadOwned = PlayerPrefs.HasKey(OwnedKey);
        _savedOwned = PlayerPrefs.GetInt(OwnedKey);
        PlayerPrefs.DeleteKey(CoinsKey);
        PlayerPrefs.DeleteKey(OwnedKey);
    }

    [TearDown]
    public void RestorePrefs()
    {
        if (_hadCoins) PlayerPrefs.SetInt(CoinsKey, _savedCoins); else PlayerPrefs.DeleteKey(CoinsKey);
        if (_hadOwned) PlayerPrefs.SetInt(OwnedKey, _savedOwned); else PlayerPrefs.DeleteKey(OwnedKey);
        PlayerPrefs.Save();
    }

    private static CharacterBlueprint CreateBlueprint(string assetName, bool ownedByDefault)
    {
        var blueprint = ScriptableObject.CreateInstance<CharacterBlueprint>();
        ((Object)blueprint).name = assetName;
        blueprint.ownedByDefault = ownedByDefault;
        return blueprint;
    }

    [Test]
    public void Coins_RoundTrip_ReturnsStoredValue()
    {
        SaveData.Coins = 137;
        Assert.That(SaveData.Coins, Is.EqualTo(137));
    }

    [Test]
    public void Coins_MissingKey_DefaultsToZero()
    {
        Assert.That(SaveData.Coins, Is.EqualTo(0));
    }

    [Test]
    public void Coins_NegativeWrite_ClampsToZero()
    {
        SaveData.Coins = -25;
        Assert.That(SaveData.Coins, Is.EqualTo(0));
    }

    [Test]
    public void Coins_CorruptNegativeStore_ReadsAsZero()
    {
        PlayerPrefs.SetInt(CoinsKey, -9999);
        Assert.That(SaveData.Coins, Is.EqualTo(0));
    }

    [Test]
    public void Ownership_DefaultFlag_OwnedWithoutPurchase()
    {
        var starter = CreateBlueprint(BlueprintAssetName, ownedByDefault: true);
        Assert.That(SaveData.IsCharacterOwned(starter), Is.True);
        Object.DestroyImmediate(starter);
    }

    [Test]
    public void Ownership_Unpurchased_NotOwned()
    {
        var locked = CreateBlueprint(BlueprintAssetName, ownedByDefault: false);
        Assert.That(SaveData.IsCharacterOwned(locked), Is.False);
        Object.DestroyImmediate(locked);
    }

    [Test]
    public void Ownership_Purchase_PersistsAcrossReads()
    {
        var locked = CreateBlueprint(BlueprintAssetName, ownedByDefault: false);
        SaveData.SetCharacterOwned(locked);
        Assert.That(SaveData.IsCharacterOwned(locked), Is.True);
        Object.DestroyImmediate(locked);
    }

    [Test]
    public void Ownership_KeyedByAssetName_IndependentPerBlueprint()
    {
        var purchased = CreateBlueprint(BlueprintAssetName, ownedByDefault: false);
        var other = CreateBlueprint(BlueprintAssetName + "_Other", ownedByDefault: false);
        try
        {
            SaveData.SetCharacterOwned(purchased);
            Assert.That(SaveData.IsCharacterOwned(purchased), Is.True);
            Assert.That(SaveData.IsCharacterOwned(other), Is.False);
        }
        finally
        {
            PlayerPrefs.DeleteKey("CharacterOwned." + BlueprintAssetName + "_Other");
            Object.DestroyImmediate(purchased);
            Object.DestroyImmediate(other);
        }
    }
}
