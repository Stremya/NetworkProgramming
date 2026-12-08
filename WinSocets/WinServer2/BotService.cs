using System;
using System.Collections.Generic;

public class BotService
{
    private List<string> _phrases = new List<string>
    {
        "Интересно!",
        "Я согласен.",
        "Давай сменим тему?",
        "Хорошая мысль.",
        "А ты уверен?",
        "Расскажи подробнее.",
        "Ого!"
    };

    private Random _random = new Random();

    public string GetRandomResponse()
    {
        int index = _random.Next(_phrases.Count);
        return _phrases[index];
    }
}