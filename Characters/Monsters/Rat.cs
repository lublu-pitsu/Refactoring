using System.Collections.Generic;
using RPG_Game.Enums;
using RPG_Game.Items;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Monsters;

/// <summary>
/// Представляет обычную крысу — слабого противника начального уровня.
/// Обладает низким запасом здоровья и наносит небольшой физический урон.
/// </summary>
public class Rat(int monsterLevel)
        : Monster(name: "Крыса",
                health: ScaleStat(40, monsterLevel, 10),
                armor: ScaleStat(5, monsterLevel),
                damage: ScaleStat(8, monsterLevel, 2),
                expReward: ScaleStat(10, monsterLevel, 2),
                goldReward: ScaleStat(2, monsterLevel),
                level: monsterLevel)
{
        protected override BattleMessages Messages { get; } = new()
        {
                DamageMessages =
                {
                        "🐀 Крыса с визгом бросается на героя!",
                        "🐀 Крыса впивается зубами в противника!",
                        "🦷 Крыса яростно кусает героя!",
                        "🐀 Крыса резко бросается вперёд и наносит удар!",
                        "🩸 Острые зубы крысы вонзаются в героя!"
                },
                MissMessages =
                {
                        "🐀 Крыса бросается на героя, но промахивается!",
                        "💨 Герой успевает отдёрнуть ногу от клыков крысы!",
                        "🐀 Крыса щёлкает зубами в пустоте!",
                        "🐀 Крыса прыгает на героя, но тот успевает увернуться!",
                        "💨 Крыса проносится мимо героя!"
                }
        };
        
        public override List<Item> Loot { get; } =
        [
                new ("Крысиный хвост",
                        "Обычный крысиный хвост. Алхимики иногда используют такие вещи.",
                        ItemTypes.Junk,1),

                new ("Грязный кусок ткани",
                        "Обрывок старой одежды, найденный в крысиных тоннелях.",ItemTypes.Junk),

                new ("Косточка",
                        "Маленькая кость неизвестного происхождения.",ItemTypes.Junk),

                new ("Обглоданная монета",
                        "Крыса явно не разбирается в ценностях.",
                        ItemTypes.Junk,1),

                new ("Рваная пуговица",
                        "Старая пуговица, которую крыса зачем-то утащила в нору.",ItemTypes.Junk),

                new ("Сломанная деревянная щепка",
                        "Просто кусок дерева. Крыса считала его сокровищем.",ItemTypes.Junk),

                new ("Грязный кусочек сыра",
                        "Пахнет подозрительно, но ещё съедобен.",
                        ItemTypes.Junk,2),

                new ("Блестящий камешек",
                        "Обычный камень, который почему-то понравился крысе.",ItemTypes.Junk),

                new ("Клок шерсти",
                        "Чей-то старый клочок шерсти, найденный в подвале.",ItemTypes.Junk),

                new ("Старая пуговица",
                        "Непонятно, почему крыса решила, что это сокровище.",ItemTypes.Junk),

                new ("Ключ от неизвестной двери",
                        "Старый ключ, найденный в пыльном углу.",
                        ItemTypes.Junk,5)
        ];
}