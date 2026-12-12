using RPG_Game.Items;
using RPG_Game.Magic;

namespace RPG_Game.Characters.Heroes;

/// <summary>Вывод списков героя на консоль.</summary>
public static class HeroView
{
    /// <summary>
    /// Отображает список предметов, находящихся в инвентаре героя.
    /// </summary>
    public static void ShowInventory(this Hero hero)
    {
        if (hero.Inventory.Count != 0)
        {
           Console.WriteLine($"🎒 Инвентарь {hero.Name}:");
           hero.ShowItems(hero.Inventory.ToArray());
        }
        else Console.WriteLine($"🎒 Инвентарь {hero.Name} пуст.");
    }

    /// <summary>
    /// Отображает список доступных предметов.
    /// </summary>
    /// <param name="items">Массив предметов для отображения.</param>
    public static void ShowItems(this Hero hero, Item[] items)
    {
        if (items.Length == 0) return;
        int number = 1;
        foreach (Item item in items)
        { 
            Console.Write($"{number++}. ");
            item.ShowDescription();
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Выводит на экран список заклинаний с учётом режима отображения.
    /// </summary>
    /// <param name="spells">Список заклинаний для отображения.</param>
    /// <param name="_isForLearning">Указывает, отображаются ли заклинания для изучения.</param>
    public static void ShowSpells(this Hero hero, List<Spell> spells, bool _isForLearning = false)
    {
        var counter = 0;
        foreach (var spell in spells)
        {
            counter++;
            Console.Write($"{counter}. {spell.SpellName}   ");
            Console.Write($"Наносит урона: {spell.GetDamage(hero)}   ");
            if (spell is { NeedResource: 0, GiveResource: 0 })
            {
                Console.WriteLine();
                continue;
            }
            Console.WriteLine(spell.NeedResource > 0
                ? $"Требуется: {hero.ResourceName} {spell.NeedResource}"
                : $"Даёт: {hero.ResourceName} {spell.GiveResource}");
            if (_isForLearning) Console.WriteLine($"Стоимость обучения: {spell.NeedGold} зол.   (В наличии {hero.Money} зол.)");
        }
    }
}