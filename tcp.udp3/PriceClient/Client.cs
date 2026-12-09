using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace PriceClient
{
    class Client
    {
        static async Task Main(string[] args)
        {
            // Использование UdpClient без привязки к порту 
            using var udp = new UdpClient();

            // Адрес сервера
            var serverEp = new IPEndPoint(IPAddress.Loopback, 8888);

            Console.WriteLine("Клиент цен готов. Введите название детали или 'exit' для выхода.");
            Console.WriteLine("Формат запроса автоматически добавляется как GET_PRICE:<текст>\n");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input)) continue;
                if (input.ToLower() == "exit") break;

                // Формирование команды протокола
                string command = $"GET_PRICE:{input}";
                byte[] sendBytes = Encoding.UTF8.GetBytes(command);

                try
                {
                    // Отправка запроса
                    await udp.SendAsync(sendBytes, sendBytes.Length, serverEp);

                    udp.Client.ReceiveTimeout = 5000;
                    var result = await udp.ReceiveAsync();

                    string response = Encoding.UTF8.GetString(result.Buffer);

                    // Парсинг ответа
                    if (response.StartsWith("PRICE:"))
                    {
                        var parts = response.Split(':');
                        Console.WriteLine($"Ответ: {parts[1]} стоит {parts[2]} руб.");
                    }
                    else if (response.StartsWith("NOT_FOUND:") || response.StartsWith("ERROR:"))
                    {
                        Console.WriteLine($"Ответ сервера: {response}");
                    }
                    else
                    {
                        Console.WriteLine($"Необработанный ответ: {response}");
                    }
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
                {
                    Console.WriteLine("Таймаут: Сервер не ответил за 5 секунд.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Критическая ошибка: {ex.Message}");
                }
            }
        }
    }
}