using System;
using System.Collections.Generic;
using RPG_Game.Enums;
using RPG_Game.Items;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Monsters;

/// <summary>
/// Представляет зомби — ожившего мертвеца.
/// Может восстанавливать здоровье во время боя.
/// </summary>
public class Zombie(int monsterLevel)
    : Monster(name:"Зомби", 
        health: ScaleStat(120, monsterLevel, 25),
        armor: ScaleStat(15, monsterLevel, 2),
        damage: ScaleStat(25, monsterLevel, 3),
        expReward: ScaleStat(35, monsterLevel, 2),
        goldReward: ScaleStat(10, monsterLevel),
        level: monsterLevel)
{
    private const int RegenerationAmount = 10;
    private const int RegenerationChance = 30;

    protected override BattleMessages Messages => new()
    {
        DamageMessages =
        {
            "🧟 Зомби медленно тянется к герою и наносит удар!",
            "🧟 Зомби с хрипом обрушивает гнилые руки на героя!",
            "☠️ Зомби вцепляется в героя мёртвой хваткой!",
            "🧟 Зомби рычит и наносит тяжёлый удар!",
            "☠️ Гнилая рука зомби обрушивается на противника!"
        },
        MissMessages =
        {
            "🧟 Зомби замахивается, но герой успевает отойти!",
            "💨 Медленный удар зомби проходит мимо героя!",
            "🧟 Зомби тянется к герою, но не может его достать!",
            "☠️ Зомби хватает воздух вместо героя!",
            "🧟 Зомби с рыком наносит удар, но промахивается!"
        },
        SpecialMessages =
        {
            "🧟 Зомби восстанавливает часть потерянного здоровья!",
            "☠️ Тело зомби начинает срастаться, и его раны затягиваются!",
            "🧟 Гнилые ткани зомби восстанавливаются прямо на глазах!",
            "☠️ Зомби регенерирует и возвращает часть здоровья!",
            "🧟 Зомби поднимается после удара, восстанавливая свои силы!"
        }
    };
    
    public override List<Item> Loot { get; } =
    [
        new ("Гнилая рука",
            "Часть тела зомби. Лучше не спрашивать, зачем это кому-то нужно.",ItemTypes.Junk),

        new ("Сломанная костяная пуговица",
            "Старая пуговица от одежды, которую носил зомби при жизни.",ItemTypes.Junk),

        new ("Рваный кусок одежды",
            "Обрывок старой одежды, покрытый следами времени.",ItemTypes.Junk),

        new ("Старая монета",
            "Потемневшая монета, найденная среди останков.",
            ItemTypes.Junk,5),

        new ("Гнилой зуб",
            "Отвратительный трофей. Алхимики могут найти ему применение.",
            ItemTypes.Junk,3),

        new Item(
            "Костяной осколок",
            "Обломок кости неизвестного происхождения.",
            ItemTypes.Junk,5),

        new ("Ржавый медальон",
            "Старая вещь с изображением, которое уже невозможно разобрать.",
            ItemTypes.Junk,25),

        new ("Заплесневелый кошелёк",
            "Пустой кошелёк, который когда-то принадлежал живому человеку.",ItemTypes.Junk),

        new ("Старая записка",
            "Пожелтевший лист бумаги с неразборчивым текстом.",
            ItemTypes.Junk,10),

        new ("Горсть могильной земли",
            "Земля с места, где когда-то покоился зомби.",
            ItemTypes.Junk,15),
        
        new ("Тёмный осколок души",
            "Странный кристалл, сохранивший часть энергии нежити.",
            ItemTypes.Valuable,100),

        new ("Проклятое кольцо",
            "Украшение, которое лучше не надевать без подготовки.",
            ItemTypes.Valuable,150)
    ];

    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        if (damage <= Armor || new Random().Next(100) >= RegenerationChance) return;
        Messages.ShowSpecialMessage();
        Console.WriteLine($"Восстанавлено {RegenerationAmount} здоровья!");
        Health += RegenerationAmount;
    }
}