using System;
using System.Collections.Generic;
using RPG_Game.Characters.Heroes;
using RPG_Game.Enums;
using RPG_Game.Items;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Monsters;

/// <summary>
/// Представляет горящего элементаля — существо из огненной энергии.
/// Имеет шанс нанести дополнительный урон огнём во время атаки.
/// </summary>
public class BurningElemental(int monsterLevel) 
    : Monster(name: "Горящий элементаль",
        stats: new MonsterStats(
            Health: ScaleStat(100, monsterLevel, 20),
            Armor: ScaleStat(10, monsterLevel, 2),
            Damage: ScaleStat(30, monsterLevel, 15),
            ExpReward: ScaleStat(60, monsterLevel, 2),
            GoldReward: ScaleStat(15, monsterLevel)),
        level: monsterLevel)
{
    private const int FireChance = 30;
    private const int FireDamage = 20;

    protected override BattleMessages Messages => new()
    {
        DamageMessages =
        {
            "🔥 Элементаль обрушивает огненный удар на героя!",
            "🔥 Пламя вспыхивает вокруг элементаля и поражает героя!",
            "🌋 Элементаль выпускает поток раскалённой энергии!",
            "🔥 Огненный кулак элементаля обрушивается на противника!",
            "🔥 Элементаль вспыхивает и атакует героя бушующим пламенем!"
        },
        MissMessages =
        {
            "🔥 Огненный удар элементаля проходит мимо героя!",
            "💨 Пламя проносится рядом с героем!",
            "🔥 Элементаль выпускает поток огня, но промахивается!",
            "🌋 Огненная атака ударяет рядом с героем!",
            "🔥 Герой успевает увернуться от пылающего удара!"
        },
        SpecialMessages =
        {
            "🔥 Элементаль усиливает удар бушующим пламенем!",
            "🔥 Огненная энергия вспыхивает на теле героя!",
            "🔥 Элементаль окутывает героя пламенем!",
            "🔥 Жар от атаки элементаля обжигает героя!",
            "🔥 Пламя в руках элементаля вспыхивает с новой силой и обжигает героя!"
        }
    };
    public override List<Item> Loot { get; } =
    [
        new ("Осколок огненного ядра",
            "Кусочек кристаллизованного пламени из сердца элементаля.",
            ItemTypes.Junk, 25),
        
        new ("Тлеющий уголь",
            "Обычный уголь, который всё ещё хранит тепло элементаля.",
            ItemTypes.Junk, 5),

        new ("Пепельный камень",
            "Серый камень, пропитанный остатками огненной магии.",
            ItemTypes.Junk, 10),
        
        new ("Огненный кристалл",
            "Редкий кристалл, наполненный энергией пламени.",
            ItemTypes.Valuable,100),
        
        new ("Пылающее ядро элементаля",
            "Источник силы огненного создания. Очень ценная находка.",
            ItemTypes.Rare,250),

        new ("Обугленный кусок брони",
            "Остаток доспеха несчастного воина, поглощённого пламенем.", 
            ItemTypes.Junk),

        new ("Горячий камешек",
            "Нагретый камень. Красиво светится, но бесполезен.",
            ItemTypes.Junk),

        new ("Искра элементаля",
            "Маленький огненный дух, застывший внутри кристалла.",
            ItemTypes.Junk,75),
        
        new ("Пепел древнего пламени",
            "Говорят, этот пепел сохраняет часть магии побеждённого элементаля.",
            ItemTypes.Valuable,150)
    ];
    
    public override void Attack(Hero target, int? damage = null)
    {
        var realDamage = damage ?? Damage;
        if (!IsAlive) return;
        if (realDamage > target.Armor)
        {
            target.TakeDamage(realDamage);
            Messages.ShowDamageMessage();
            Console.WriteLine($"{Name} наносит {realDamage - target.Armor} урона {target.Name}!");
            Console.WriteLine($"{target.Name}, здоровье {target.Health}/{target.MaxHealth}!");
            var fireAttack = new Random().Next(100) < FireChance;
            if (fireAttack)
            {
                target.TakeDamage(FireDamage, true);
                Messages.ShowSpecialMessage();
                Console.WriteLine($"Нанесено {FireDamage} дополнительного урона от огня🔥!");
                Console.WriteLine($"{target.Name}, здоровье {target.Health}/{target.MaxHealth}!");
            }
        }
        else Messages.ShowMissMessage();
        Console.WriteLine();
    }
}