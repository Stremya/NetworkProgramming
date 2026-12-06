using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Client2
{
    static async Task Main()
    {
        const int port = 11000;

        Console.WriteLine("Что запросить у сервера?");
        Console.WriteLine("1 - время");
        Console.WriteLine("2 - дату");
        Console.Write("Ваш выбор: ");
        string choice = Console.ReadLine(); 

        string request;
        if (choice == "1")
            request = "time";
        else if (choice == "2")
            request = "date";
        else
        {
            Console.WriteLine("Неверный выбор.");
            return;
        }

        Socket socket = new Socket(AddressFamily.InterNetwork,
                                   SocketType.Stream,
                                   ProtocolType.Tcp);
        await socket.ConnectAsync(IPAddress.Loopback, port);

        await socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(request)),
                               SocketFlags.None);

        byte[] buffer = new byte[1024];
        int received = await socket.ReceiveAsync(new ArraySegment<byte>(buffer),
                                                 SocketFlags.None);
        string response = Encoding.UTF8.GetString(buffer, 0, received);

        Console.WriteLine($"Получено от сервера: {response}");

        socket.Shutdown(SocketShutdown.Both);
        socket.Close();
    }
}