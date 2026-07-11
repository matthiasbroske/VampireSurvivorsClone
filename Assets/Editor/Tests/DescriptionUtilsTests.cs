using NUnit.Framework;
using Vampire;

public class DescriptionUtilsTests
{
    [Test]
    public void FloatUpgrade_Positive_PrefixedWithPlusAndScaledToPercent()
    {
        Assert.That(DescriptionUtils.GetUpgradeDescription("Damage", 0.5f), Is.EqualTo("Damage: +50%\n"));
    }

    [Test]
    public void FloatUpgrade_Negative_NoPlusPrefix()
    {
        Assert.That(DescriptionUtils.GetUpgradeDescription("Cooldown", -0.25f), Is.EqualTo("Cooldown: -25%\n"));
    }

    [Test]
    public void IntUpgrade_Positive_PrefixedWithPlus()
    {
        Assert.That(DescriptionUtils.GetUpgradeDescription("Armor", 2), Is.EqualTo("Armor: +2\n"));
    }

    [Test]
    public void IntUpgrade_Negative_NoPlusPrefix()
    {
        Assert.That(DescriptionUtils.GetUpgradeDescription("Armor", -1), Is.EqualTo("Armor: -1\n"));
    }
}
