using System;
using System.Collections.Generic;
using RPG_Game.Characters.Monsters;

namespace RPG_Game.Items;

public class Backpack
{
    private readonly List<Item> _items = [];

    public IReadOnlyList<Item> Items => _items;

    public void Add(Item item)
    {
        _items.Add(item);
        item.ShowDescription();
        Console.WriteLine($"{item.Name} добавлен в инвентарь");
        Console.WriteLine();
    }

    public void Remove(Item item, Wallet? walletForSale = null)
    {
        if (!_items.Remove(item)) return;

        if (walletForSale == null)
        {
            Console.WriteLine($"{item.Name} выброшен из рюкзака\n");
            return;
        }

        walletForSale.Add(item.Price);
        Console.WriteLine($"Вы продали {item.Name}! Получено {item.Price} зол.\n");
        Console.WriteLine();
    }

    public void TakeLoot(Monster monster)
    {
        if (monster.Loot.Count == 0) return;
        Item item = monster.Loot[Random.Shared.Next(monster.Loot.Count)];
        Console.WriteLine($"🎁 С {monster.Name} выпал предмет: {item.Name}");
        Add(item);
    }
}
