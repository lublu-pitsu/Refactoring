namespace RPG_Game.Interfaces;

/// <summary>
/// Определяет способность персонажа восстанавливать здоровье себе
/// </summary>
public interface IHealer
{
    int HealPower { get; }
    
    /// <summary>
    /// Восстанавливает здоровье текущего персонажа.
    /// </summary>
    void Heal();
}