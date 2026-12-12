using System;
using System.Collections;
using System.Collections.Generic;

namespace RPG_Game.Messages;

/// <summary>
/// Набор фраз, из которого выводится случайная.
/// </summary>
public sealed class MessageList : IEnumerable<string>
{
    private readonly List<string> _phrases;

    public MessageList() => _phrases = [];
    public MessageList(int capacity) => _phrases = new List<string>(capacity);
    public void Add(string phrase) => _phrases.Add(phrase);
    public int Count => _phrases.Count;
    public string GetRandom() =>
        _phrases.Count == 0 ? string.Empty : _phrases[Random.Shared.Next(_phrases.Count)];
    public void Show()
    {
        if (_phrases.Count == 0) return;
        Console.WriteLine(GetRandom());
    }

    public IEnumerator<string> GetEnumerator() => _phrases.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}