using RPG_Game.Characters.Heroes;
using RPG_Game.Input;

namespace RPG_Game.Game;

public static class HeroFactory
{
    /// <summary>
    /// Создаёт нового персонажа игрока.
    /// Определяет выбранный класс героя и возвращает соответствующий объект.
    /// </summary>
    public static Hero CreatePlayer()
    {
        Console.Write("Введите имя героя: ");
        var heroName = Console.ReadLine();
        Console.WriteLine("Выберите класс героя:");
        Console.WriteLine("1. Друид  2. Следопыт  3. Маг  4. Менестрель  5. Астромант  6. Пират  7. Шаман  8. Колдун  9. Воин  10. Циркач");
        var choice = InputValidator.GetValidInput(10);
        switch (choice)
        {
            case 1:
                return new Druid(heroName);
            case 2:
                return new Ranger(heroName);
            case 3:
                return new Mage(heroName);
            case 4:
                return new Minstrel(heroName);
            case 5:
                return new Astromancer(heroName);
            case 6:
                return new Pirate(heroName);
            case 7:
                return new Shaman(heroName);
            case 8:
                return new Warlock(heroName);
            case 9:
                return new Warrior(heroName);
            default: 
                return new Trickster(heroName);
        }
    }
}