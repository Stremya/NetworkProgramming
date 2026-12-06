using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client2
{
    static void Main()
    {
        const int port = 11000;

        // Пользователь с клавиатуры выбирает, что запросить
        Console.WriteLine("Что запросить у сервера?");
        Console.WriteLine("1 - время");
        Console.WriteLine("2 - дату");
        Console.Write("Ваш выбор: ");
        string choice = Console.ReadLine(); 

        // Перевод выборa пользователя в слово-команду для сервера
        string request;
        if (choice == "1")
            request = "time";
        else if (choice == "2")
            request = "date";
        else
        {
            Console.WriteLine("Неверный выбор.");
            Console.ReadKey();
            return; 
        }

        Socket socket = new Socket(AddressFamily.InterNetwork,
                                   SocketType.Stream,
                                   ProtocolType.Tcp);
        socket.Connect(new IPEndPoint(IPAddress.Loopback, port));

        // Отправляем запрос
        socket.Send(Encoding.UTF8.GetBytes(request));

        // Ждём и читаем ответ
        byte[] buffer = new byte[1024];
        int received = socket.Receive(buffer);
        string response = Encoding.UTF8.GetString(buffer, 0, received);

        Console.WriteLine($"Получено от сервера: {response}");

        socket.Shutdown(SocketShutdown.Both);
        socket.Close();

        Console.ReadKey();
    }
}