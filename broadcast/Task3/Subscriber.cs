using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Subscriber
{
    static void Main()
    {
        int port = 7200;
        var multicastGroup = IPAddress.Parse("239.1.1.1");

        using var udp = new UdpClient();

        udp.Client.SetSocketOption(
            SocketOptionLevel.Socket,
            SocketOptionName.ReuseAddress,
            true);

        // Привязывание к порту 7200 на всех интерфейсах..
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, port));

        // вступание в multicast-группу.
        udp.JoinMulticastGroup(multicastGroup);

        Console.WriteLine($"Вступили в группу {multicastGroup}:{port}. Ожидание сообщений... (Ctrl+C для выхода)");

        try
        {
            while (true)
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                byte[] receivedBytes = udp.Receive(ref remoteEndPoint);
                string message = Encoding.UTF8.GetString(receivedBytes);

                Console.WriteLine($"[Multicast] {message} (от {remoteEndPoint})");
            }
        }
        finally
        {
            udp.DropMulticastGroup(multicastGroup);
            Console.WriteLine("Покинули группу. Завершение.");
        }
    }
}