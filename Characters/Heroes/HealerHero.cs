using RPG_Game.Interfaces;
using RPG_Game.Messages;

namespace RPG_Game.Characters.Heroes;

/// <summary>
/// Базовый класс героя, способного лечить себя.
/// </summary>
public abstract class HealerHero(
    string name,
    int health,
    int armor,
    int strength,
    int agility,
    int stamina,
    int intellect,
    int spirit)
    : Hero(name, health, armor, strength, agility, stamina, intellect, spirit), IHealer
{
    public virtual int HealPower => (Intellect + Spirit) / 2;

    protected abstract BattleMessages HealingMessages { get; }

    public void Heal()
    {
        HealingMessages.ShowHealMessage();
        RestoreHealth(HealPower);
    }
}