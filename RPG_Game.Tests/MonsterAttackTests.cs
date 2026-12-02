using RPG_Game.Characters.Heroes;
using RPG_Game.Characters.Monsters;
using System.IO;
using Xunit;
using Moq;

namespace RPG_Game.Tests;

public class MonsterAttackTests
{
    private static Hero CreateHero(string heroClass) => heroClass switch
    {
        "Druid"       => new Druid("Тест"),
        "Warrior"     => new Warrior("Тест"),
        _ => throw new ArgumentException("Неизвестный класс")
    };

    private static Monster CreateMonster(string monsterClass, int lvl) => monsterClass switch
    {
        "BurningElemental" => new BurningElemental(lvl),// урон: 30
        "Vampire" => new Vampire(lvl),                  // урон: 20
        _ => throw new ArgumentException("Неизвестный монстр")
    };

    [Theory]
    [InlineData("Druid", "Vampire", 1, 55)]      // класс, монстр, уровень монстра, сколько должно остаться хп
    [InlineData("Warrior", "Vampire", 1, 70)]
    public void Vampire_AttackHero_ReceivesExpectedDamage(string heroClass, string monsterClass, int lvl, int heroHP)
    {
        var hero = CreateHero(heroClass);
        var monster = CreateMonster(monsterClass, lvl);

        monster.Attack(hero, monster.Damage);

        Assert.Equal(heroHP, hero.Health);
    }

    [Theory]
    [InlineData("Druid", "Vampire", 1, 60, 14)]      // класс, монстр, уровень монстра, сколько должно остаться хп, урон
    [InlineData("Druid", "Vampire", 1, 60, 15)]
    [InlineData("Druid", "Vampire", 1, 59, 16)]
    public void Vampire_DamageNearArmor_RespectsBoundary(string heroClass, string monsterClass, int lvl, int heroHP, int damage)
    {
        var hero = CreateHero(heroClass);
        var monster = CreateMonster(monsterClass, lvl);

        monster.Attack(hero, damage);

        Assert.Equal(heroHP, hero.Health);
    }

    [InlineData("Druid", "Vampire", 1)]      // класс, монстр, уровень монстра
    [InlineData("Druid", "BurningElemental", 1)]
    [Theory]
    public void Monster_Dead_DontDamage(string heroClass, string monsterClass, int lvl) 
    {
        var hero = CreateHero(heroClass);
        var monster = CreateMonster(monsterClass, lvl);
        monster.TakeDamage(100000);

        monster.Attack(hero, 100);

        Assert.Equal(hero.MaxHealth, hero.Health);
    }

    [Fact]
    public void Vampire_HealHP_OverMaxHP() 
    {
        var hero = CreateHero("Druid");
        var monster = CreateMonster("Vampire", 1);

        monster.Attack(hero, monster.Damage);

        Assert.Equal(125, monster.Health);//изначальное хп: 120
    }

    [Fact]
    public void BurningElemental_Hit_DoesNotHealItself()
    {
        var hero = CreateHero("Druid");
        var monster = CreateMonster("BurningElemental", 1);

        monster.Attack(hero, monster.Damage);

        Assert.Equal(100, monster.Health);   // здоровье элементаля не изменилось
    }

    [Fact]
    public void BurningElemental_Hit_FireIsRandom()
    {
        var results = new HashSet<int>();

        for (var i = 0; i < 200; i++)
        {
            var hero = CreateHero("Druid");
            var monster = CreateMonster("BurningElemental", 1);

            monster.Attack(hero, monster.Damage);

            results.Add(hero.Health);
        }

        Assert.Equal(2, results.Count);
        Assert.Contains(45, results);
        Assert.Contains(25, results);
    }

    [Fact]
    public void BurningElemental_ArmorEqualsDamage_NoFire()
    {
        for (var i = 0; i < 200; i++)
        {
            var hero = CreateHero("Warrior");
            var monster = CreateMonster("BurningElemental", 1);

            monster.Attack(hero, monster.Damage);

            Assert.Equal(hero.MaxHealth, hero.Health);
        }
    }

    [Theory]
    [InlineData("Vampire", 2, 45)]      // монстр, уровень, ожидаемое хп
    [InlineData("Vampire", 3, 35)]
    public void Attack_AfterLevelUp_UsesUpdatedStats(string monsterClass, int lvl, int heroHP)
    {
        var hero = CreateHero("Druid");
        var monster = CreateMonster(monsterClass, lvl);

        monster.Attack(hero, monster.Damage);

        Assert.Equal(heroHP, hero.Health);
    } 

    [Theory]
    [InlineData("Druid", "Vampire", 5)]      // класс, монстр, количество строк
    [InlineData("Warrior", "Vampire", 1)]
    [InlineData("Warrior", "BurningElemental", 1)]
    public void Attack_Output_WritesExpectedNumberOfLines(string heroClass, string monsterClass, int expectedLines)
    {
        var originalOut = Console.Out;
        var writer = new Mock<TextWriter> { CallBase = true };
        try
        {
            var hero = CreateHero(heroClass);
            var monster = CreateMonster(monsterClass, 1);
            Console.SetOut(writer.Object);

            monster.Attack(hero, monster.Damage);

            writer.Verify(w => w.WriteLine(It.IsAny<string>()),
            Times.Exactly(expectedLines));
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }   
}