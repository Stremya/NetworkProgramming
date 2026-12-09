using System;
using PriceServer.Core;

namespace PriceServer
{
    class Server
    {
        static void Main(string[] args)
        {
            int port = 8888;
            var service = new PricingService(port);

            // Подписка на события для вывода в консоль
            service.OnQueryReceived += (ip, part, price) =>
            {
                string status = price.HasValue ? $"Цена: {price}" : "Не найдено";
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ЗАПРОС от {ip}: '{part}' -> {status}");
            };

            service.OnError += (ip, msg) =>
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ОШИБКА ({ip}): {msg}");
                Console.ResetColor();
            };

            service.OnInfo += (msg) =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ИНФО: {msg}");
                Console.ResetColor();
            };

            Console.WriteLine($"Сервер запущен на порту {port}. Ожидание запросов...");
            Console.WriteLine("Для остановки нажмите Ctrl+C.");

            service.StartListeningFixed();

            // Блокировка потока, чтобы программа не завершилась сразу
            Console.ReadLine();
            service.Stop();
        }
    }
}