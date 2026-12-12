using RPG_Game.Characters.Heroes;
using RPG_Game.Input;

namespace RPG_Game.Game;

public static class Mentor
{
    /// <summary>
    /// Позволяет герою посетить наставника, просмотреть доступные неизученные заклинания и изучить выбранное.
    /// </summary>
    public static void Visit(Hero hero)
    {
        Console.Clear();
        Console.WriteLine("📚 Ты входишь в дом наставника.\n");
        Console.WriteLine("Наставник: Добро пожаловать.");
        Console.WriteLine("📚 Наставник внимательно смотрит на тебя.");
        var spells = hero.SpellsToLearn.Where(x => x.NeedLevel <= hero.Level.Level).ToList();
        if (!spells.Any())
        {
            Console.WriteLine("Наставник: Я пока не могу научить тебя ничему новому.\n");
            return;
        } 
        Console.WriteLine("Наставник: Я могу обучить тебя новому заклинанию.\n");
        hero.ShowSpells(spells, true);
        Console.WriteLine("\nВыбери заклинание для изучения (0 - выход в город)");
        var choice = InputValidator.GetValidInput(spells.Count, 0);
        if (choice <= 0) return;
        var spell = spells.Where((x,i) => i==choice-1).Single();
        hero.LearnSpell(spell);
    }
}