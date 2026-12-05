using System;
using System.Collections.Generic;
using System.Threading;
using RPG_Game.Characters.Monsters;
using RPG_Game.Characters.Heroes;
using RPG_Game.Enums;
using RPG_Game.Game;
using RPG_Game.Items;
using RPG_Game.Messages;
using RPG_Game.MonsterGeneration;

namespace RPG_Game.World;

/// <summary>
/// Управляет случайными приключениями и встречами игрока.
/// Определяет случайное событие и запускает соответствующее приключение.
/// </summary>
public static class EncounterSystem
{
    private static Hero _hero;
    private const int MinGold = 2;
    private const int MaxGoldExclusive = 13;
    private static readonly List<Item> _travelItems =
    [
    new("Кривой рог",
        "Небольшой рог единорога.",
        ItemTypes.Junk,20),

    new("Старая монета",
        "Потёртая монета неизвестного происхождения.",
        ItemTypes.Junk,10),

    new("Странный камень",
        "Гладкий камень необычного цвета. Выглядит совершенно бесполезно.",
        ItemTypes.Junk,5),

    new("Перо ворона",
        "Большое чёрное перо.",
        ItemTypes.Junk,7),

    new("Клык зверя",
        "Острый клык неизвестного хищника.",
        ItemTypes.Junk,12),

    new("Пучок трав",
        "Свежие травы, собранные на лесной тропе.",
        ItemTypes.Junk,8),

    new("Старая карта",
        "Потрёпанная карта с непонятными отметками.",
        ItemTypes.Junk,18),

    new("Ржавый ключ",
        "Старый ключ неизвестного назначения.",
        ItemTypes.Junk,10),

    new(
        "Кусок янтаря",
        "Небольшой кусочек янтаря.",
        ItemTypes.Junk,25),

    new("Кроличья лапка",
        "Старая кроличья лапка. Говорят, приносит удачу.",
        ItemTypes.Junk,6),

    new("Зуб гоблина",
        "Небольшой кривой зуб.",
        ItemTypes.Junk,5),

    new("Осколок кристалла",
        "Маленький полупрозрачный осколок.",
        ItemTypes.Junk,30),

    new("Старая фляга",
        "Потрёпанная металлическая фляга.",
        ItemTypes.Junk,12),

    new("Перо совы",
        "Мягкое серое перо.",
        ItemTypes.Junk,6),

    new("Неизвестный амулет",
        "Небольшой амулет с непонятным символом.",
        ItemTypes.Junk,25),

    new("Костяная пуговица",
        "Старая пуговица из кости.",
        ItemTypes.Junk,3),

    new("Красивый камень",
        "Небольшой гладкий камень необычной формы.",
        ItemTypes.Junk,4),

    new("Сломанный медальон",
        "Старый медальон с повреждённой застёжкой.",
        ItemTypes.Junk,20),

    new("Сухой гриб",
        "Странный гриб, который выглядит совершенно обычным.",
        ItemTypes.Junk,3),

    new("Старая ложка",
        "Потёртая металлическая ложка.",
        ItemTypes.Junk,5),

    new("Порванный мешочек",
        "Старый мешочек, найденный на дороге.",
        ItemTypes.Junk,7),

    new("Кусок ткани",
        "Небольшой кусок плотной ткани.",
        ItemTypes.Junk,4),

    new("Птичье яйцо",
        "Небольшое яйцо, найденное в траве.",
        ItemTypes.Junk,8),

    new("Старая пряжка",
        "Потёртая металлическая пряжка.",
        ItemTypes.Junk,9),

    new("Осколок стекла",
        "Небольшой кусок цветного стекла.",
        ItemTypes.Junk,5)
];
    
    /// <summary>
    /// Создаёт случайного монстра для встречи с героем.
    /// Уровень монстра определяется на основе уровня героя.
    /// </summary>
    /// <param name="heroLevel">Текущий уровень героя.</param>
    /// <returns>Случайно выбранный монстр.</returns>
    private static Monster GetRandomMonster(int heroLevel)
    {
        int monsterLevel = Math.Max(1, heroLevel + new Random().Next(-2, 3));
        var monsters = MonsterCatalog.Monsters
            .Where(x => x.MinLevel <= heroLevel && x.MaxLevel >= heroLevel).ToList();
        return monsters[new Random().Next(monsters.Count)].Create(monsterLevel);
    }

    
    /// <summary>
    /// Создаёт нападение случайного монстра на героя
    /// </summary>
    private static void MonsterEncounter()
    {
        var monster = GetRandomMonster(_hero.Level.Level);
        Console.WriteLine($"Вам повстречался на пути {monster.Name}, {monster.Level} уровень");
        var battle = new Battle();
        battle.OnMonsterDefeated += monster =>
        {
            Console.WriteLine();
            _hero.Level.AddExperience(monster.ExpReward);
            Console.WriteLine();
            _hero.AddMoney(monster.GoldReward);
            _hero.TakeLoot(monster);
        };
        battle.Start(_hero, monster);
    }

    /// <summary>
    /// Выбирает случайное приключения для героя
    /// </summary>
    public static void StartRandomEncounter(this Hero hero, int adventureNumber)
    {
        _hero = hero;
        var choice = new Random().Next(100);
        switch (adventureNumber)
        {
            case 1:
                MonsterEncounter();
                break;
            case 2:
                _hero.RestorationOfInitialResourceAndHealth();
                BadEncounter(choice);
                break;
            case 3:
                _hero.RestorationOfInitialResourceAndHealth();
                GoodEncounter(choice);
                break;
            case 4:
                _hero.RestorationOfInitialResourceAndHealth();
                NeutralEncounter();
                break;
        }
    }
    
    private static void BadEncounter(int choice)
    {
        switch (choice)
        {
            case < 33:
                var gold = new Random().Next(MinGold, MaxGoldExclusive);
                if (_hero.Money<gold) gold = _hero.Money;
                if (gold != 0)
                {
                    _hero.RemoveMoney(gold);
                    AdventureMessages.ShowGoldLossMessage();
                    Console.WriteLine(" - " + gold + " золотых!");
                }
                else AdventureMessages.ShowGoldLossAttemptMessage();
                break;
            case < 66: //игрок теряет немного здоровья и теряет сознание
                AdventureMessages.ShowKnockOutMessage();
                var health1 = _hero.MaxHealth/10;
                var lessHealth1 = new Random().Next(health1/2,health1*2);
                if (lessHealth1 > _hero.Health) lessHealth1 = _hero.Health-1;
                _hero.TakeDamage(lessHealth1, true);
                Console.WriteLine(" - " + lessHealth1 + " здоровья!");
                Console.WriteLine("Потеря сознания будет длиться 10 секунд!");
                Thread.Sleep(10000);
                AdventureMessages.ShowAwakeMessage();
                break;
            case < 100: //игрок теряет здоровье. Если здоровья остаётся 1, то он теряет сознание
                AdventureMessages.ShowDamageMessage();
                var health2 = _hero.MaxHealth/10;
                var lessHealth2 = new Random().Next(health2/3,health2*3);
                if (lessHealth2 > _hero.Health)
                {
                    lessHealth2 = _hero.Health-1;
                    AdventureMessages.ShowKnockOutMessage();
                    Console.WriteLine("Потеря сознания будет длиться 15 секунд!");
                    Thread.Sleep(15000);
                    AdventureMessages.ShowAwakeMessage();
                }
                _hero.TakeDamage(lessHealth2, true);
                Console.WriteLine(" - " + lessHealth2 + " здоровья!");
                break;
        }
    }
    private static void GoodEncounter(int choice)
    {
        switch (choice)
        {
            case < 33:
                if (_hero.Health == _hero.MaxHealth)
                {
                    AdventureMessages.ShowFullHealthHealMessage();
                    break;
                }
                AdventureMessages.ShowHealMessage();
                var health = _hero.MaxHealth/10;
                var healthForRestore = new Random().Next(health/2,health*2);
                var needHealth = _hero.MaxHealth - _hero.Health;
                if (needHealth < healthForRestore) healthForRestore = needHealth;
                Console.WriteLine(" + " + healthForRestore + " здоровья!");
                _hero.RestoreHealth(healthForRestore);
                break;
            case < 66:
                AdventureMessages.ShowItemMessage();
                Item item = _travelItems[new Random().Next(_travelItems.Count)];
                _hero.AddItem(item);
                break;
            case < 100:
                AdventureMessages.ShowGoldFoundMessage();
                var gold = new Random().Next(MinGold, MaxGoldExclusive);
                _hero.AddMoney(gold);
                Console.WriteLine(" +  " + gold + " золотых!");
                break;
        }
    }
    private static void NeutralEncounter() => AdventureMessages.ShowTravelMessage();
}