using RPG_Game.Characters.Heroes;
using RPG_Game.Interfaces;
using System.IO;
using Xunit;
using Moq;

namespace RPG_Game.Tests;

public class HeroHealingTests
{
    private static Hero CreateHero(string heroClass) => heroClass switch
    {
        "Druid"    => new Druid("Тест"),   // хп: 60
        "Shaman"   => new Shaman("Тест"),  // хп: 62
        "Minstrel" => new Minstrel("Тест"),// хп: 58
        _ => throw new ArgumentException("Неизвестный класс")
    };

    [Theory]
    [InlineData("Druid", 27)]      // класс, на сколько лечит
    [InlineData("Shaman", 25)]
    [InlineData("Minstrel", 16)]
    public void Heal_WoundedHero_RestoresHealPower(string heroClass, int restored)
    {
        var hero = CreateHero(heroClass);
        hero.TakeDamage(40, ignoreArmor: true);

        ((IHealer)hero).Heal();

        Assert.Equal(hero.MaxHealth - 40 + restored, hero.Health);
    }

    [Theory]
    [InlineData("Druid")]      // класс
    [InlineData("Shaman")]
    [InlineData("Minstrel")]
    public void Heal_OverHealHero_MaxHP(string heroClass)
    {
        var hero = CreateHero(heroClass);
        hero.TakeDamage(10, ignoreArmor: true);

        ((IHealer)hero).Heal();

        Assert.Equal(hero.MaxHealth, hero.Health);
    }

    [Theory]
    [InlineData("Druid", 27)]      // класс, на сколько лечит
    [InlineData("Shaman", 25)]
    [InlineData("Minstrel", 16)]
    public void Heal_DeadHero_Revival(string heroClass, int restored)
    {
        var hero = CreateHero(heroClass);
        hero.TakeDamage(hero.MaxHealth, ignoreArmor: true);

        ((IHealer)hero).Heal();

        Assert.Equal(restored, hero.Health);
        Assert.True(hero.IsAlive);
    }

    [Theory]
    [InlineData("Druid", 27)]      // класс, на сколько лечит
    [InlineData("Shaman", 25)]
    [InlineData("Minstrel", 16)]
    public void Heal_OverDamageHero_Revival(string heroClass, int restored)
    {
        var hero = CreateHero(heroClass);
        hero.TakeDamage(100, ignoreArmor: true);

        ((IHealer)hero).Heal();

        Assert.Equal(restored, hero.Health);
        Assert.True(hero.IsAlive);
    }

    [Theory]
    [InlineData("Druid")]      // класс
    [InlineData("Shaman")]
    public void Heal_DoubleHealHero_ReachesMaxHealth(string heroClass)
    {
        var hero = CreateHero(heroClass);
        hero.TakeDamage(50, ignoreArmor: true);

        ((IHealer)hero).Heal();
        ((IHealer)hero).Heal();

        Assert.Equal(hero.MaxHealth, hero.Health);
    }

    [Fact]
    public void Heal_NoDamageDruid_MaxHP()
    {
        var druid = new Druid("Друид");

        ((IHealer)druid).Heal();

        Assert.Equal(druid.MaxHealth, druid.Health);
    }

    [Theory]
    [InlineData("Druid", 33)]      // класс, на сколько лечит
    [InlineData("Shaman", 30)]
    [InlineData("Minstrel", 19)]
    public void HealPower_AfterLevelUp_UsesUpdatedStats(string heroClass, int expected)
    {
        var hero = CreateHero(heroClass);

        hero.Level.AddExperience(50);

        Assert.Equal(expected, ((IHealer)hero).HealPower);
    }

    [Theory]
    [InlineData("Druid", 26, 0)]      // класс, получаемый урон, не вылеченный
    [InlineData("Druid", 27, 0)]
    [InlineData("Druid", 28, 1)]
    [InlineData("Minstrel", 15, 0)]
    [InlineData("Minstrel", 16, 0)]
    [InlineData("Minstrel", 17, 1)]
    public void Heal_NearMaxHealth_RespectsUpperBound(string heroClass, int damage, int dontHeal)
    {
        var hero = CreateHero(heroClass);
        hero.TakeDamage(damage, ignoreArmor: true);

        ((IHealer)hero).Heal();

        Assert.Equal(hero.MaxHealth - dontHeal, hero.Health);
    }

    [Theory]
    [InlineData("Druid")]      // класс
    [InlineData("Shaman")]
    [InlineData("Minstrel")]
    public void Heal_Once_WritesExactlyOneMessage(string heroClass)
    {
        var originalOut = Console.Out;
        var writer = new Mock<TextWriter> { CallBase = true };
        try
        {
            var hero = CreateHero(heroClass);
            Console.SetOut(writer.Object);

            ((IHealer)hero).Heal();

            writer.Verify(w => w.WriteLine(It.IsAny<string>()), Times.Once);
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }
}