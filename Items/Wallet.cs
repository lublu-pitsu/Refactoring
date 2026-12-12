using System;

namespace RPG_Game.Items;

public class Wallet(int initialGold = 0)
{
    public int Gold { get; private set; } = initialGold;

    public bool HasEnough(int amount) => Gold >= amount;

    public void Add(int amount) => Gold += Math.Max(0, amount);

    public bool TrySpend(int amount)
    {
        if (!HasEnough(amount)) return false;
        Gold -= amount;
        return true;
    }
}
