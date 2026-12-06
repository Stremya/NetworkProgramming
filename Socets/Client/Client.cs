/*
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        const int port = 11000;

        // Сокет такого же типа, как у сервера (TCP/IPv4)
        Socket socket = new Socket(AddressFamily.InterNetwork,
                                   SocketType.Stream,
                                   ProtocolType.Tcp);

        // Подключение к серверу на этой же машине
        socket.Connect(new IPEndPoint(IPAddress.Loopback, port));
        string serverAddress = socket.RemoteEndPoint.ToString();

        // Отправление приветствия
        string message = "Привет, сервер!";
        socket.Send(Encoding.UTF8.GetBytes(message));

        // Ожидание ответа сервера
        byte[] buffer = new byte[1024];
        int received = socket.Receive(buffer);
        string reply = Encoding.UTF8.GetString(buffer, 0, received);

        Console.WriteLine($"В {DateTime.Now:HH:mm} от [{serverAddress}] получена строка: {reply}");

        // Закрытие соединения
        socket.Shutdown(SocketShutdown.Both);
        socket.Close();

        Console.ReadKey(); 
    }
}
*/