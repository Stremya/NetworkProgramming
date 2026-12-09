using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        using var udp = new UdpClient();

        // разрешить сокету отправку broadcast-пакетов.
        udp.EnableBroadcast = true;

        // таймаут приёма ответов: 3 секунды.
        udp.Client.ReceiveTimeout = 3000;

        // Адрес назначения: глобальный broadcast (255.255.255.255), порт 7100.
        // Пакет получат ВСЕ устройства в локальной подсети, слушающие порт 7100.
        var broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, 7100);

        string query = "ГДЕ_СЕРВЕР?";
        byte[] queryBytes = Encoding.UTF8.GetBytes(query);

        // Отправка "крик" на всю сеть.
        udp.Send(queryBytes, queryBytes.Length, broadcastEndPoint);
        Console.WriteLine($"Broadcast отправлен: \"{query}\" на {broadcastEndPoint}");

        int foundServers = 0;
        try
        {
            while (true)
            {
                IPEndPoint senderEndPoint = new IPEndPoint(IPAddress.Any, 0);
                byte[] responseBytes = udp.Receive(ref senderEndPoint);
                string response = Encoding.UTF8.GetString(responseBytes);

                if (response.Trim() == "Я_СЕРВЕР")
                {
                    foundServers++;
                    Console.WriteLine($"Найден сервер по адресу {senderEndPoint.Address}!");
                }
            }
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
        {
            // Таймаут истёк — больше ответов не будет
        }

        if (foundServers == 0)
        {
            Console.WriteLine("Сервер не найден.");
        }
        else
        {
            Console.WriteLine($"Всего найдено серверов: {foundServers}");
        }
    }
}