using RPG_Game.Characters.Heroes;

namespace RPG_Game.Tests;

public class ResourceRulesTests
{
    private static Hero CreateHero(string heroClass) => heroClass switch
    {
        "Druid" => new Druid("Тест"),
        "Ranger" => new Ranger("Тест"),
        "Mage" => new Mage("Тест"),
        "Minstrel" => new Minstrel("Тест"),
        "Astromancer" => new Astromancer("Тест"),
        "Pirate" => new Pirate("Тест"),
        "Shaman" => new Shaman("Тест"),
        "Warlock" => new Warlock("Тест"),
        "Warrior" => new Warrior("Тест"),
        "Trickster" => new Trickster("Тест"),
        _ => throw new ArgumentException("Неизвестный класс")
    };

    [Theory]
    [InlineData("Mage", 50, 52)]
    [InlineData("Mage", 99, 100)]
    [InlineData("Mage", 100, 100)]
    [InlineData("Pirate", 50, 48)]
    [InlineData("Warrior", 50, 48)]
    [InlineData("Trickster", 50, 48)]
    [InlineData("Pirate", 1, 0)]
    public void RestorationOfInitialResourceAndHealth_ChangesResourceByClassRule(string heroClass, int before, int expected)
    {
        var hero = CreateHero(heroClass);
        hero.Resource = before;

        hero.RestorationOfInitialResourceAndHealth();

        Assert.Equal(expected, hero.Resource);
    }

    [Fact]
    public void RestorationOfInitialResourceAndHealth_RestoresTwoPercentOfMaxHealth()
    {
        var hero = CreateHero("Mage");
        hero.TakeDamage(20, true);

        hero.RestorationOfInitialResourceAndHealth();

        Assert.Equal(31, hero.Health);
    }

    [Fact]
    public void RestorationOfInitialResourceAndHealth_DoesNotExceedMaxHealth()
    {
        var hero = CreateHero("Mage");

        hero.RestorationOfInitialResourceAndHealth();

        Assert.Equal(hero.MaxHealth, hero.Health);
    }

    [Theory]
    [InlineData("Mage", 106, 106)]
    [InlineData("Trickster", 104, 104)]
    [InlineData("Pirate", 100, 100)]
    [InlineData("Warrior", 100, 100)]
    [InlineData("Ranger", 100, 10)]
    public void LevelUp_ChangesResourceByClassRule(string heroClass, int expectedMax, int expected)
    {
        var hero = CreateHero(heroClass);
        hero.Resource = 10;

        hero.Level.AddExperience(50);

        Assert.Equal(expectedMax, hero.MaxResource);
        Assert.Equal(expected, hero.Resource);
    }

    [Theory]
    [InlineData("Druid", 100)]
    [InlineData("Ranger", 100)]
    [InlineData("Mage", 100)]
    [InlineData("Minstrel", 100)]
    [InlineData("Astromancer", 100)]
    [InlineData("Pirate", 0)]
    [InlineData("Shaman", 100)]
    [InlineData("Warlock", 100)]
    [InlineData("Warrior", 0)]
    [InlineData("Trickster", 0)]
    public void NewHero_StartsWithExpectedResource(string heroClass, int expected)
    {
        var hero = CreateHero(heroClass);

        Assert.Equal(expected, hero.Resource);
    }

    [Theory]
    [InlineData("Druid")]
    [InlineData("Ranger")]
    [InlineData("Mage")]
    [InlineData("Minstrel")]
    [InlineData("Astromancer")]
    [InlineData("Pirate")]
    [InlineData("Shaman")]
    [InlineData("Warlock")]
    [InlineData("Warrior")]
    [InlineData("Trickster")]
    public void NewHero_HasMaxResource100(string heroClass)
    {
        var hero = CreateHero(heroClass);

        Assert.Equal(100, hero.MaxResource);
    }

    [Theory]
    [InlineData("Druid")]
    [InlineData("Ranger")]
    [InlineData("Mage")]
    [InlineData("Minstrel")]
    [InlineData("Astromancer")]
    [InlineData("Pirate")]
    [InlineData("Shaman")]
    [InlineData("Warlock")]
    [InlineData("Warrior")]
    [InlineData("Trickster")]
    public void SecondSpell_NeedsLevel2AndGold40(string heroClass)
    {
        var hero = CreateHero(heroClass);

        var spell = Assert.Single(hero.SpellsToLearn);
        Assert.Equal(2, spell.NeedLevel);
        Assert.Equal(40, spell.NeedGold);
    }

    [Fact]
    public void LearnSpell_WithoutGold_DoesNotLearnSpell()
    {
        var hero = CreateHero("Mage");
        var spell = hero.SpellsToLearn[0];

        hero.LearnSpell(spell);

        Assert.Contains(spell, hero.SpellsToLearn);
        Assert.DoesNotContain(spell, hero.LearnedSpells);
    }
}