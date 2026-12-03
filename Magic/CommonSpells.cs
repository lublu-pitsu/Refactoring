using RPG_Game.Audio;
using RPG_Game.Messages;

namespace RPG_Game.Magic;
/// <summary>
/// Заклинания, которые есть у нескольких классов героев.
/// </summary>
public static class CommonSpells
{
    public static Spell Punch(string heroName, int giveResource = 0) =>
    new("Бить голыми руками")
    {
        GiveResource = giveResource,
        GetDamage = hero => hero.Strength,
        Messages = new()
        {
            DamageMessages =
            {
                $"👊 {heroName} атакует врага кулаком!",
                $"💥 {heroName} наносит противнику мощный удар!",
                $"🥊 {heroName} бросается в рукопашную атаку!"
            },
            MissMessages =
            {
                $"👊 {heroName} замахивается, но удар проходит мимо!",
                $"💨 {heroName} пытается ударить врага, но тот уклоняется!",
                $"🥊 {heroName} промахивается и едва не теряет равновесие!"
            }
        },
        Sound = new SpellSound("Sounds/Spells/Punch_Hit.mp3", "Sounds/Spells/Punch_Cast.mp3")
    };
}
