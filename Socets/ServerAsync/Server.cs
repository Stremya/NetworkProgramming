/*
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Server
{
    static async Task Main()
    {
        const int port = 11000;

        Socket socket = new Socket(AddressFamily.InterNetwork,
                                   SocketType.Stream,
                                   ProtocolType.Tcp);

        // Асинхронное подключение (адрес и порт отдельными аргументами)
        await socket.ConnectAsync(IPAddress.Loopback, port);
        string serverAddress = socket.RemoteEndPoint.ToString();

        string message = "Привет, сервер!";
        await socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(message)),
                               SocketFlags.None);

        byte[] buffer = new byte[1024];
        int received = await socket.ReceiveAsync(new ArraySegment<byte>(buffer),
                                                 SocketFlags.None);
        string reply = Encoding.UTF8.GetString(buffer, 0, received);

        Console.WriteLine($"В {DateTime.Now:HH:mm} от [{serverAddress}] получена строка: {reply}");

        socket.Shutdown(SocketShutdown.Both);
        socket.Close();
    }
}
*/