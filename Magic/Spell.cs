using RPG_Game.Audio;
using RPG_Game.Characters.Heroes;
using RPG_Game.Characters.Monsters;
using RPG_Game.Messages;

namespace RPG_Game.Magic;

public class Spell(string spellName)
{
    public string SpellName { get; } = spellName;
    public int NeedResource { get; init; }
    public int GiveResource { get; init; }
    
    public int NeedLevel { get; init; }
    public int NeedGold { get; init; }
    public Func<Hero, int> GetDamage { get; set; }
    public BattleMessages Messages { get; set; } 
    
    public SpellSound Sound { get; set; } 

    public void PlayCastSound() => Sound.PlayCastSound();
    public void PlayHitSound() => Sound.PlayHitSound();

    public void ShowDamageMessage() => Messages.ShowDamageMessage();
    public void ShowMissMessage() => Messages.ShowMissMessage();
}