using System;
using System.Threading;
using RPG_Game.Characters.Heroes;
using RPG_Game.Enums;
using RPG_Game.Input;
using RPG_Game.World;

namespace RPG_Game.Game;

/// <summary>
/// Управляет основным игровым процессом.
/// Отвечает за запуск игры, взаимодействие игрока с меню
/// и последовательность выполнения игровых действий.
/// </summary>
public static class GameLoop
{
    private static Hero _hero;
    private static bool _isRunning;
    private static bool _isCityActive;
    
    public static void Start()
    {
        _isRunning = true;
        _hero = HeroFactory.CreatePlayer();
        while (_isRunning)
        {
            _hero.ShowMainMenu(HandleMainMenuChoice);
            Console.WriteLine("Нажми любую клавишу для продолжения...");
            Console.ReadKey();
            if (!_hero.IsAlive) GameOver();
        }
    }
    
    /// <summary>
    /// Обрабатывает выбор игрока из меню города
    /// и запускает соответствующее действие.
    /// </summary>
    private static void HandleTownMenuChoice(int choice)
    {
        _hero.RestorationOfInitialResourceAndHealth();
        switch (choice)
        {
            case 1:
                // Посетить таверну
                Console.WriteLine("Вы посетили таверну");
                break;
            case 2:
                // Пойти к аптекарю
                Console.WriteLine("Вы пошли к аптекарю");
                break;
            case 3:
                ScrapDealer.Visit(_hero);
                break;
            case 4:
                // Прогуляться
                Console.WriteLine("Вы прогуливаетесь по городу");
                break;
            case 5:
                Mentor.Visit(_hero);
                break;
            case 6:
                Console.WriteLine($"{_hero.Name} выходит из города");
                _isCityActive = false;
                break;
        }
        Console.WriteLine("Нажми любую клавишу для продолжения...");
        Console.ReadKey();
    }
    
    /// <summary>
    /// Обрабатывает выбор игрока из главного меню
    /// и запускает соответствующее действие.
    /// </summary>
    private static void HandleMainMenuChoice(int choice)
    {
        switch (choice)
        {
            case 1:
                _hero.RestorationOfInitialResourceAndHealth();
                _hero.DisplayCharacterStats();
                break;
            case 2:
                _hero.RestorationOfInitialResourceAndHealth();
                _hero.ShowInventoryMenu();
                break;
            case 3:
                _hero.DisplayHeader();
                _hero.HaveRest();
                break;
            case 4:
                _isCityActive = true;
                while (_isCityActive)
                {
                    _hero.RestorationOfInitialResourceAndHealth();
                    _hero.ShowTownMenu(HandleTownMenuChoice);
                }
                break;
            case 5:
                _hero.DisplayHeader();
                var random =  new Random();
                _hero.StartRandomEncounter(random.Next(1, 4));
                break;
            case 6:
                _isRunning = false;
                break;
        }
    }

    private static void GameOver()
    {
        Console.Clear();
        Console.WriteLine("💀 GAME OVER 💀");
        Console.WriteLine();
        Console.WriteLine($"{_hero.Name} погиб...");
        Console.WriteLine();
        Console.WriteLine("Спасибо за игру!");
        _isRunning = false;
    }
}