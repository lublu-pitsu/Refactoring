using System;
using System.Collections.Generic;

namespace RPG_Game.Messages;

public abstract class Messages
{
    /// <summary>
    /// Выводит случайное сообщение из переданного списка.
    /// </summary>
    protected static void ShowRandomMessage(List<string> messages)
    {
        string message = messages[Random.Shared.Next(messages.Count)];
        Console.WriteLine(message);
    }
}