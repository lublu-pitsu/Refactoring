using RPG_Game.Characters.Heroes;
using RPG_Game.Enums;
using RPG_Game.Items;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Monsters;

/// <summary>
/// Представляет монстра-вампира, который атакует противников и восстанавливает здоровье, высасывая их жизненные силы.
/// </summary>
public class Vampire(int monsterLevel)
    : Monster(name: "Вампир",
        stats: new MonsterStats(
            Health: ScaleStat(120, monsterLevel, 15),
            Armor: ScaleStat(8, monsterLevel, 2),
            Damage: ScaleStat(20, monsterLevel, 10),
            ExpReward: ScaleStat(70, monsterLevel, 3),
            GoldReward: ScaleStat(20, monsterLevel)),
        level: monsterLevel)
{
    protected override BattleMessages Messages => new()
    {
        DamageMessages =
        {
            "🩸 Вампир впивается клыками в героя!",
            "🧛 Вампир стремительно бросается на героя и кусает его!",
            "🌑 Вампир атакует героя стремительным ударом когтей!",
            "🩸 Вампир пронзает кожу героя острыми клыками!",
            "🦇 Вампир возникает из тени и обрушивается на героя!"
        },
        MissMessages =
        {
            "🦇 Вампир промахивается, скользнув мимо героя!",
            "🌑 Вампир бросается из тени, но герой успевает увернуться!",
            "🩸 Вампир щёлкает клыками в опасной близости от героя!",
            "💨 Вампир стремительно проносится мимо противника!",
            "🧛 Вампир пытается схватить героя, но тот вырывается!"
        },
        SpecialMessages =
        {
            "🩸 Вампир впивается в героя клыками и высасывает его жизненную силу!",
            "🧛 Алые глаза вампира вспыхивают, пока он вытягивает жизнь из тела героя!",
            "🌑 Вампир окутывает героя тьмой и поглощает его жизненную энергию!",
            "🩸 Вампир высасывает жизненные силы героя, а его собственные раны затягиваются!",
            "🦇 Превратившись в рой летучих мышей, вампир набрасывается на героя и пожирает его жизненную энергию!"
        }
    };
    
    public override List<Item> Loot { get; } =
    [
        new ("Вампирский клык",
            "Острый клык, сохранивший следы древней тёмной магии.",
            ItemTypes.Junk, 25),

        new ("Сгусток застывшей крови",
            "Тёмный сгусток крови, оставшийся после гибели вампира.",
            ItemTypes.Junk, 10),

        new ("Обрывок чёрного плаща",
            "Кусок ткани с плаща ночного охотника.",
            ItemTypes.Junk, 5),

        new ("Кровавый рубин",
            "Алый драгоценный камень, мерцающий в тусклом свете.",
            ItemTypes.Valuable, 100),

        new ("Сердце вампира",
            "Мистический орган, в котором сохранились остатки вампирской силы.",
            ItemTypes.Rare, 250),

        new ("Сломанный медальон",
            "Старинный медальон с потускневшим портретом неизвестной женщины.",
            ItemTypes.Junk),

        new ("Прах ночного охотника",
            "Серая пыль, оставшаяся на месте гибели вампира.",
            ItemTypes.Junk, 15),

        new ("Кровавый кристалл",
            "Кристалл, напитанный жизненной энергией жертв вампира.",
            ItemTypes.Valuable, 150),

        new ("Серебряное кольцо",
            "Старинное кольцо, которое вампир когда-то носил при жизни.",
            ItemTypes.Junk, 35),

        new ("Сущность древнего вампира",
            "Сгусток тёмной энергии, хранящий частицу силы древнего бессмертного.",
            ItemTypes.Rare, 350)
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
            Messages.ShowSpecialMessage();
            Console.WriteLine($"🩸 Вампир вытянул жизненные силы героя и восстановил {realDamage - target.Armor} здоровья");
            Health += realDamage - target.Armor;
        }
        else Messages.ShowMissMessage();
        Console.WriteLine();
    }
}