using NUnit.Framework;
using UnityEngine;
using Vampire;

public class CharacterBlueprintTests
{
    private CharacterBlueprint _blueprint;

    [SetUp]
    public void CreateBlueprint()
    {
        _blueprint = ScriptableObject.CreateInstance<CharacterBlueprint>();
    }

    [TearDown]
    public void DestroyBlueprint()
    {
        Object.DestroyImmediate(_blueprint);
    }

    [TestCase(0, 10f)]
    [TestCase(9, 10f)]
    [TestCase(10, 13f)]
    [TestCase(19, 13f)]
    [TestCase(20, 16f)]
    [TestCase(29, 16f)]
    [TestCase(30, 20f)]
    [TestCase(99, 20f)]
    public void LevelToExpIncrease_TierThresholds(int level, float expected)
    {
        Assert.That(_blueprint.LevelToExpIncrease(level), Is.EqualTo(expected));
    }
}
