using System;
using RPG_Game.Characters.Heroes;
using RPG_Game.Characters.Monsters;
using RPG_Game.Interfaces;
using RPG_Game.Enums;

namespace RPG_Game.Game;

/// <summary>
/// Класс, отвечающий за проведение боя между героем и монстром.
/// Выполняет атаки участников и определяет победителя.
/// </summary>
public class Battle
{
    public event Action<Monster>? OnMonsterDefeated;
    public void Start(Hero hero, Monster monster)
    {
        Console.WriteLine("Начинается бой!");
        Console.WriteLine($"{hero.Name} против {monster.Name}");
        while (true)
        {
            Console.WriteLine("Нажмите любую клавишу для атаки");
            Console.ReadKey();
            TurnResult result;
            do result = hero.ShowBattleMenu(monster, choice => HandleBattleChoice(hero, monster, choice));
            while (result == TurnResult.NotSpent);

            if (!monster.IsAlive)
            {
                Console.WriteLine($"{monster.Name} повержен!\t {hero.Name} победил!");
                OnMonsterDefeated?.Invoke(monster);
                break;
            }
            if (result == TurnResult.Escaped) break;
            Console.WriteLine();
            monster.Attack(hero);
            if (!hero.IsAlive)
            {
                Console.WriteLine($"{hero.Name} повержен!\t {monster.Name} победил!");
                break;
            }
        }
    }
    
    /// <summary>
    /// Обрабатывает выбор игрока во время битвы
    /// и запускает соответствующее действие.
    /// </summary>
    private static TurnResult HandleBattleChoice(Hero hero, Monster monster, int choice)
    {
        switch (choice)
        {
            case 1:
                var spellIndex = hero.ShowAttackMenu(monster)-1;
                if (spellIndex < 0) return TurnResult.NotSpent;
                var spellForAttack = hero.LearnedSpells[spellIndex];
                hero.Attack(monster, spellForAttack);
                return TurnResult.Spent;
            case 2:
                Console.WriteLine("Выпить зелье");
                return TurnResult.Spent;
            case 3:
                if (new Random().Next(100) < 50)
                {
                    Console.WriteLine("Вам удалось сбежать!");
                    return TurnResult.Escaped;
                }
                Console.WriteLine("Вы попытались сбежать, но ничего не вышло!");
                return TurnResult.Spent;
            case 4:
                Console.WriteLine($"{hero.Name} стоит и ничего не делает...");
                return TurnResult.Spent;
            case 5:
                if (hero is IHealer healer) healer.Heal();
                Console.WriteLine($"{hero.Name}, здоровье {hero.Health}/{hero.MaxHealth}!");
                return TurnResult.Spent;
            default:
                return TurnResult.NotSpent;
        }
    }
}