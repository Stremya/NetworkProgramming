using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server2
{
    static void Main()
    {
        const int port = 11000;

        Socket listener = new Socket(AddressFamily.InterNetwork,
                                     SocketType.Stream,
                                     ProtocolType.Tcp);
        listener.Bind(new IPEndPoint(IPAddress.Any, port));
        listener.Listen(10);
        Console.WriteLine($"Сервер запущен, порт {port}. Ожидаю запросы...");

        while (true)
        {
            Socket client = listener.Accept(); // ожидание подключения клиента

            // Принятие запроса клиента 
            byte[] buffer = new byte[1024];
            int received = client.Receive(buffer);
            string request = Encoding.UTF8.GetString(buffer, 0, received)
                                      .Trim()          // срезание пробелов по краям
                                      .ToLower();      // приведение к нижнему регистру

            string response;
            if (request == "time")
                response = DateTime.Now.ToString("HH:mm:ss");   // только время
            else if (request == "date")
                response = DateTime.Now.ToString("dd.MM.yyyy"); // только дата
            else
                response = "Неизвестный запрос";

            Console.WriteLine($"Клиент запросил: \"{request}\" -> отправляю: {response}");

            client.Send(Encoding.UTF8.GetBytes(response));

            // после отправки сервер разрывает соединение
            client.Shutdown(SocketShutdown.Both);
            client.Close();
        }
    }
}