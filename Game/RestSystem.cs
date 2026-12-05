using System;
using System.Formats.Tar;
using System.Threading;
using RPG_Game.Characters.Heroes;
using RPG_Game.Interfaces;

namespace RPG_Game.Game;

/// <summary>
/// Управляет процессом отдыха героя.
/// </summary>
public static class RestSystem
{
    /// <summary>
    /// Полностью восстанавливает здоровье и ресурс героя.
    /// У Пирата, Воина и Циркача отдых восстанавливает только здоровье, ресурс не меняется.
    /// </summary>
    public static void HaveRest(this Hero hero)
    {
        Console.WriteLine($"{hero.Name} присаживается у костра и довольно вздыхает");
        Console.WriteLine("Отдых будет длиться 10 секунд!");
        Thread.Sleep(10000);
        hero.RestoreFullHealth();
        if (hero.ClassName != "Пират" && hero.ClassName != "Циркач"  && hero.ClassName != "Воин" && hero is IResourсeCharacter user)
        {
            user.RestoreFullResource();
            Console.WriteLine($"Здоровье и {hero.ResourceName} {hero.Name} полностью восстановлены!");
        }
        else Console.WriteLine($"Здоровье {hero.Name} полностью восстановлено!");
        
    }
}