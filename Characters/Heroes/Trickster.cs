using RPG_Game.Audio;
using RPG_Game.Enums;
using RPG_Game.Magic;
using RPG_Game.Progression;

namespace RPG_Game.Characters.Heroes;

/// <summary>
/// Представляет циркача — ловкого и непредсказуемого бойца, использующего акробатику,
/// трюки и хитрые приёмы для нанесения урона.
/// Основывается на ловкости и обладает запасом адреналина.
/// </summary>
public class Trickster(string name) 
    : Hero(name, 
        health:58, 
        armor:14,
        strength:14, 
        agility:32, 
        stamina:18, 
        intellect:16, 
        spirit:22)
{
    protected internal override string ClassName =>  "Циркач";
    public override Resources ResourceName => Resources.Адреналин;
    protected override string NoResourceMessage => "Недостаточно адреналина!";
    protected internal override bool LosesResourceOutOfCombat => true;
    protected override StatGrowth StatGrowth => new (1, 4, 2, 1, 2, 1,2);
    public override int Resource { get; set; } = 0;
    public override int MaxResource { get; set; } = 100;
    public override List<Spell> LearnedSpells { get; set; } 
        = [new("Бить голыми руками")
            {
                GiveResource = 15,
                GetDamage = trickster => trickster.Strength,
                Messages = new()
                {
                    DamageMessages =
                    {
                        "👊 Циркач атакует врага кулаком!",
                        "💥 Циркач наносит противнику мощный удар!",
                        "🥊 Циркач бросается в рукопашную атаку!"
                    },
                    MissMessages =
                    {
                        "👊 Циркач замахивается, но удар проходит мимо!",
                        "💨 Циркач пытается ударить врага, но тот уклоняется!",
                        "🥊 Циркач промахивается и едва не теряет равновесие!"
                    }
                },
                Sound = new SpellSound("Sounds/Spells/Punch_Hit.mp3", "Sounds/Spells/Punch_Cast.mp3")
            },
            new("Жонглирование клинками")
                {
                    GiveResource = 25,
                    GetDamage = trickster => (int)Math.Round(trickster.Agility * 1.5),
                    Messages = new()
                    {
                        DamageMessages =
                        {
                            "🔪 Циркач ловко жонглирует клинками и поражает противника!",
                            "🎪 Несколько клинков одновременно устремляются в сторону врага!",
                            "✨ Циркач превращает жонглирование в опасную атаку!"
                        },
                        MissMessages =
                        {
                            "🔪 Клинок Циркача пролетает мимо противника!",
                            "🎪 Циркач жонглирует клинками, но ни один не достигает цели!",
                            "💨 Клинки рассекают воздух рядом с врагом!"
                        }
                    },
                    Sound = new SpellSound("Sounds/Spells/Trickster/Blade_Juggling_Impact.mp3", "Sounds/Spells/Trickster/Blade_Juggling_Cast.mp3")
                }
            , new ("Акробатический выпад")
                {
                    NeedResource = 30,
                    GetDamage = trickster => (int)Math.Round((trickster.Agility + trickster.Strength) * 1.5), 
                    Messages = new()
                    {
                        DamageMessages =
                        {
                            "🤸 Циркач делает сальто и обрушивает удар на противника!",
                            "🎪 Акробатический трюк неожиданно превращается в сокрушительную атаку!",
                            "⚔️ Циркач стремительно пролетает над противником и наносит удар!"
                        },
                        MissMessages =
                        {
                            "🤸 Циркач делает сальто, но противник успевает уклониться!",
                            "🎪 Акробатический выпад проходит мимо цели!",
                            "💨 Циркач приземляется после трюка, не задев противника!"
                        }
                    },
                    Sound = new SpellSound("Sounds/Spells/Trickster/Acrobatic_Lunge_Impact.mp3", "Sounds/Spells/Trickster/Acrobatic_Lunge_Cast.mp3")
                }];
    public override List<Spell> SpellsToLearn  { get; set; }
        = [new("Смертельное представление")
                {
                    NeedLevel = Spell.SecondTierLevel,
                    NeedGold = Spell.SecondTierPrice,
                    NeedResource = 50,
                    GetDamage = trickster => trickster.Agility * 4,
                    Messages = new()
                    {
                        DamageMessages =
                        {
                            "🎪 Циркач превращает поле боя в арену и обрушивает на врага шквал ударов!",
                            "🔥 Невероятная серия трюков заканчивается сокрушительным ударом по противнику!",
                            "🤹 Циркач исполняет смертельный номер, поражая врага со всех сторон!"
                        },
                        MissMessages =
                        {
                            "🎪 Циркач устраивает невероятное представление, но противник не попадается в ловушку!",
                            "🔥 Серия акробатических трюков не достигает цели!",
                            "🤹 Смертельный номер заканчивается эффектным приземлением, но враг остаётся невредим!"
                        }
                    },
                    Sound = new SpellSound("Sounds/Spells/Trickster/Deadly_Performance_Impact.mp3", "Sounds/Spells/Trickster/Deadly_Performance_Cast.mp3")
                }];
    
}