using System.Collections.Generic;
using RPG_Game.Enums;
using RPG_Game.Items;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Monsters;

/// <summary>
/// Представляет гоблина — небольшого агрессивного противника начального уровня.
/// Обладает более высокими характеристиками, чем обычные слабые существа.
/// </summary>
public class Goblin(int monsterLevel) 
    : Monster(name: "Гоблин",
        stats: new MonsterStats(
            Health: ScaleStat(70, monsterLevel, 15),
            Armor: ScaleStat(10, monsterLevel, 2),
            Damage: ScaleStat(15, monsterLevel, 3),
            ExpReward: ScaleStat(20, monsterLevel, 2),
            GoldReward: ScaleStat(8, monsterLevel)),
        level: monsterLevel)
{
    protected override BattleMessages Messages => new()
    {
        DamageMessages =
        {
            "👺 Гоблин с визгом бросается на героя!",
            "🗡️ Гоблин ловко наносит быстрый удар!",
            "👺 Гоблин ухмыляется и вонзает оружие в противника!",
            "🗡️ Гоблин делает резкий выпад!",
            "👺 Маленький разбойник яростно атакует героя!"
        },
        MissMessages =
        {
            "👺 Гоблин бросается в атаку, но герой успевает увернуться!",
            "🗡️ Гоблин делает выпад, но промахивается!",
            "💨 Гоблин суетится и машет оружием мимо цели!",
            "👺 Гоблин замахивается слишком сильно и теряет равновесие!",
            "🗡️ Быстрый удар гоблина проходит рядом с героем!"
        }
    };
    
    public override List<Item> Loot { get; } =
    [
        new ("Медная монета",
            "Старая монета, которую гоблин нашёл где-то в грязи.",
            ItemTypes.Junk,5),

        new ("Кривой кинжал",
            "Небольшой ржавый нож гоблинской работы.",
            ItemTypes.Junk,20),

        new ("Гоблинский зуб",
            "Странный трофей, который гоблины зачем-то хранят.",
            ItemTypes.Junk,10),

        new ("Рваный мешочек",
            "Пыльный мешок с запахом леса и старой еды.",ItemTypes.Junk),

        new ("Украденное кольцо",
            "Простое кольцо, которое когда-то принадлежало путнику.",
            ItemTypes.Junk,50),

        new ("Сломанная стрела",
            "Обломок стрелы неизвестного происхождения.",ItemTypes.Junk),

        new ("Грязный самоцвет",
            "Маленький камень, который гоблин принял за сокровище.",
            ItemTypes.Junk,35),

        new ("Гоблинская безделушка",
            "Непонятный кусок металла. Возможно, для гоблина он имеет большую ценность.",
            ItemTypes.Junk,15),
        
        new ("Карта гоблинского логова",
            "Старая карта с пометками, оставленными гоблинами.",
            ItemTypes.Valuable,100),

        new ("Золотой зуб вождя гоблинов",
            "Редкий трофей, который носил сильнейший из гоблинов.",
            ItemTypes.Valuable,150)
    ];
}