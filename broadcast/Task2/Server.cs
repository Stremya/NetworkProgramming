using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        // Привязка к порту 7100. Сервер будет слушать broadcast на этом порту.
        using var udp = new UdpClient(7100);

        Console.WriteLine("Broadcast-сервер слушает порт 7100... (Ctrl+C для выхода)");

        while (true)
        {
            // Пустой endpoint для заполнения адресом отправителя.
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

            // Блокировка до получения пакета.
            byte[] receivedBytes = udp.Receive(ref remoteEndPoint);
            string message = Encoding.UTF8.GetString(receivedBytes);

            // Проверка, является ли это запросом поиска сервера.
            if (message.Trim() == "ГДЕ_СЕРВЕР?")
            {
                Console.WriteLine($"Получен запрос от {remoteEndPoint}.");

                // Ответ лично этому отправителю (unicast-ответ!).
                // Не broadcast — именно персональный ответ тому, кто спросил.
                string response = "Я_СЕРВЕР";
                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                udp.Send(responseBytes, responseBytes.Length, remoteEndPoint);
            }
        }
    }
}