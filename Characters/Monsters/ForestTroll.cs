using System;
using System.Collections.Generic;
using RPG_Game.Characters.Heroes;
using RPG_Game.Enums;
using RPG_Game.Items;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Monsters;

/// <summary>
/// Представляет лесного тролля — свирепого обитателя лесов.
/// При низком уровне здоровья впадает в ярость и наносит увеличенный урон.
/// </summary>
public class ForestTroll(int monsterLevel)
    : Monster(name: "Лесной тролль",
        stats: new MonsterStats(
            Health: ScaleStat(140, monsterLevel, 30),
            Armor: ScaleStat(20, monsterLevel, 5),
            Damage: ScaleStat(28, monsterLevel, 4),
            ExpReward: ScaleStat(50, monsterLevel, 2),
            GoldReward: ScaleStat(25, monsterLevel)),
        level: monsterLevel)
{
    private const double BerserkHealthPercent = 0.3;

    private const double BerserkDamageMultiplier = 1.5;

    protected override BattleMessages Messages => new()
    {
        DamageMessages =
        {
            "🌲🧌 Лесной тролль с рыком обрушивает кулак на героя!",
            "🌲🧌 Тролль заносит огромную лапу и наносит сокрушительный удар!",
            "💥 Тролль сотрясает землю мощным ударом!",
            "🌲🧌 Тролль ревёт и со всей силы бьёт героя!",
            "🪨 Огромный кулак тролля обрушивается на противника!"
        },
        MissMessages =
        {
            "🌲🧌 Тролль замахивается, но герой успевает отскочить!",
            "💨 Огромный кулак тролля проходит мимо героя!",
            "🌲🧌 Тролль яростно бьёт, но промахивается!",
            "🪨 Тролль обрушивает кулак на землю вместо героя!",
            "🌲🧌 Герой успевает увернуться от сокрушительного удара тролля!"
        },
        SpecialMessages =
        {
            "🌲🧌 Лесной тролль впадает в ярость! Его удары становятся сильнее!",
            "🩸 Ярость охватывает тролля! Он с новой силой бросается в атаку!",
            "🌲🧌 Глаза тролля наливаются кровью, а его ярость растёт!",
            "💢 Тролль приходит в бешенство и обрушивает на врага всю свою силу!",
            "🧌 Рёв тролля сотрясает лес! Его ярость делает его ещё опаснее!"
        }
    };

    public override List<Item> Loot { get; } =
    [
        new ("Клык тролля",
            "Огромный клык лесного тролля. Можно продать или использовать в алхимии.",
            ItemTypes.Junk,40),

        new ("Шкура тролля",
            "Толстая шкура с высокой прочностью. Ценный материал для ремесленников.",
            ItemTypes.Junk,80),

        new ("Камень из логова тролля",
            "Обычный грязный камень, который тролль таскал как сокровище.",
            ItemTypes.Junk),

        new ("Старый ржавый меч",
            "Оружие неизвестного воина, когда-то попавшего в логово тролля.",
            ItemTypes.Junk,25),

        new ("Костяной амулет",
            "Странный талисман из костей. Возможно, раньше принадлежал другому путнику.",
            ItemTypes.Junk,60),

        new ("Большая дубина тролля",
            "Тяжёлое оружие, сделанное из грубого дерева.",
            ItemTypes.Valuable,100),

        new ("Гнилой гриб",
            "Ядовитый гриб из глубины леса. Почти бесполезен.",
            ItemTypes.Junk),
        
        new ("Сердце тролля",
            "Редкий орган, сохраняющий необычную жизненную силу существа.",
            ItemTypes.Rare,250),
        
        new ("Мешок костей",
            "Непонятно, зачем тролль это хранил. Возможно, для украшения логова.",
            ItemTypes.Junk)
    ];
    
    public override void Attack(Hero target, int? damage = null)
    {
        int realDamage = damage ?? Damage;
        if (Health < MaxHealth * BerserkHealthPercent)
        {
            realDamage = (int)Math.Round(Damage*BerserkDamageMultiplier);
            Messages.ShowSpecialMessage();
        }
        base.Attack(target, realDamage);
    }
}