namespace RPG_Game.Messages;

/// <summary>
/// Содержит боевые сообщения персонажей.
/// Хранит варианты сообщений для различных действий во время боя:
/// атаки, промахов, лечения и особых эффектов.
/// </summary>
public class BattleMessages
{
    public MessageList DamageMessages { get; } = [];
    public MessageList MissMessages { get; } = [];
    public MessageList HealMessages { get; } = [];
    public MessageList SpecialMessages { get; } = [];
    
    /// <summary>
    /// Выводит случайное сообщение успешной атаки.
    /// </summary>
    public void ShowDamageMessage() => DamageMessages.Show();
    
    /// <summary>
    /// Выводит случайное сообщение о промахе.
    /// </summary>
    public void ShowMissMessage() => MissMessages.Show();
    
    /// <summary>
    /// Выводит случайное сообщение специального эффекта.
    /// </summary>
    public void ShowSpecialMessage() => SpecialMessages.Show();
    
    /// <summary>
    /// Выводит случайное сообщение лечения.
    /// </summary>
    public void ShowHealMessage() => HealMessages.Show();
}