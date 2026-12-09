using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Spy
{
    static void Main()
    {
        int port = 7200;

        using var udp = new UdpClient();

        udp.Client.SetSocketOption(
            SocketOptionLevel.Socket,
            SocketOptionName.ReuseAddress,
            true);

        // Привязывание к тому же порту.
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, port));

        Console.WriteLine("ШПИОН: Слушаю порт 7200, но НЕ в группе 239.1.1.1.");
        Console.WriteLine("Ожидаю... (должно быть пусто, Ctrl+C для выхода)");

        try
        {
            while (true)
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                byte[] receivedBytes = udp.Receive(ref remoteEndPoint);
                string message = Encoding.UTF8.GetString(receivedBytes);

                Console.WriteLine($"[ПОЛУЧЕНО НЕОЖИДАННО] {message}");
            }
        }
        catch (Exception)
        {
        }
    }
}