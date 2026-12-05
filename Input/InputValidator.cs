using System;

namespace RPG_Game.Input;

/// <summary>
/// Содержит методы для проверки и обработки пользовательского ввода.
/// </summary>
public static class InputValidator
{
    
    /// <summary>
    /// Запрашивает ввод, пока пользователь не введёт число из диапазона.
    /// </summary>
    /// <param name="max">Максимально допустимое значение.</param>
    /// <param name="min">Минимально допустимое значение.</param>
    /// <returns>Корректное числовое значение.</returns>
    public static int GetValidInput(int max, int min = 1)
    {
        while (true)
        {
            var number = Console.ReadLine();
            if (int.TryParse(number, out var choice) && (choice >= min && choice <= max))
            {
                return choice;
            }
            Console.WriteLine($"Пожалуйста, введите число от {min} до {max}!");
        }
    }
}