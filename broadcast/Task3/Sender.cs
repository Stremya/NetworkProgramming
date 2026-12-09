using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Sender
{
    static void Main()
    {
        using var udp = new UdpClient();

        // Групповой адрес multicast 
        var multicastGroup = IPAddress.Parse("239.1.1.1");
        int port = 7200;
        var groupEndPoint = new IPEndPoint(multicastGroup, port);

        // Установка TTL = 1.
        udp.Client.SetSocketOption(
            SocketOptionLevel.IP,
            SocketOptionName.MulticastTimeToLive,
            1);

        int counter = 1;
        Console.WriteLine($"Отправка multicast в группу {multicastGroup}:{port} каждые 2 сек... (Ctrl+C для выхода)");

        while (true)
        {
            string message = $"Привет группе! Сообщение №{counter}";
            byte[] sendBytes = Encoding.UTF8.GetBytes(message);

            // Отправка пакета на групповой адрес.
            // Все подписчики группы получат его одновременно.
            udp.Send(sendBytes, sendBytes.Length, groupEndPoint);
            Console.WriteLine($"[Отправлено] {message}");

            counter++;
            Thread.Sleep(2000); // Пауза 2 секунды между сообщениями.
        }
    }
}