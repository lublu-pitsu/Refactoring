namespace RPG_Game.Progression;

public record HeroStats(int Strength, int Agility, int Stamina, int Intellect, int Spirit)
{
    public HeroStats LevelUp(int level, StatGrowth growth) => this with
    {
        Strength = Strength + level * growth.StrengthMultiplier,
        Agility = Agility + level * growth.AgilityMultiplier,
        Stamina = Stamina + level * growth.StaminaMultiplier,
        Intellect = Intellect + level * growth.IntellectMultiplier,
        Spirit = Spirit + level * growth.SpiritMultiplier
    };
}