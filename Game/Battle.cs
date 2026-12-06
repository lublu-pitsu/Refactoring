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
    private static Hero? _hero;
    private static Monster? _monster;
    public void Start(Hero hero, Monster monster)
    {
        _hero = hero;
        _monster = monster;
        Console.WriteLine("Начинается бой!");
        Console.WriteLine($"{_hero.Name} против {_monster.Name}");
        while (true)
        {
            Console.WriteLine("Нажмите любую клавишу для атаки");
            Console.ReadKey();
            TurnResult result;
            do result = hero.ShowBattleMenu(_monster, HandleBattleChoice);
            while (result == TurnResult.NotSpent);

            if (!_monster.IsAlive)
            {
                Console.WriteLine($"{_monster.Name} повержен!\t {_hero.Name} победил!");
                OnMonsterDefeated?.Invoke(_monster);
                break;
            }
            if (result == TurnResult.Escaped) break;
            Console.WriteLine();
            _monster.Attack(_hero);
            if (!hero.IsAlive)
            {
                Console.WriteLine($"{_hero.Name} повержен!\t {_monster.Name} победил!");
                break;
            }
        }
    }
    
    /// <summary>
    /// Обрабатывает выбор игрока во время битвы
    /// и запускает соответствующее действие.
    /// </summary>
    private static TurnResult HandleBattleChoice(int choice)
    {
        switch (choice)
        {
            case 1:
                var spellIndex = _hero.ShowAttackMenu(_monster)-1;
                if (spellIndex < 0) return TurnResult.NotSpent;
                var spellForAttack = _hero.LearnedSpells[spellIndex];
                _hero.Attack(_monster, spellForAttack);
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
                Console.WriteLine($"{_hero!.Name} стоит и ничего не делает...");
                return TurnResult.Spent;
            case 5:
                if (_hero is IHealer healer) healer.Heal();
                Console.WriteLine($"{_hero!.Name}, здоровье {_hero.Health}/{_hero.MaxHealth}!");
                return TurnResult.Spent;
            default:
                return TurnResult.NotSpent;
        }
    }
}