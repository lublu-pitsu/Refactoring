using RPG_Game.Characters.Monsters;

namespace RPG_Game.MonsterGeneration;

/// <summary>
/// Создаёт случайного монстра для встречи с героем.
/// Уровень монстра определяется на основе уровня героя.
/// </summary>
/// <param name="heroLevel">Текущий уровень героя.</param>
/// <returns>Случайно выбранный монстр.</returns>
public static class MonsterFactory
{
    public static Monster CreateRandom(int heroLevel)
    {
        var monsterLevel = Math.Max(1, heroLevel + new Random().Next(-2, 3));
        var monsters = MonsterCatalog.Monsters
            .Where(x => x.MinLevel <= heroLevel && x.MaxLevel >= heroLevel).ToList();
        return monsters[new Random().Next(monsters.Count)].Create(monsterLevel);
    }
}