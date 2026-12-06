/*
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        const int port = 11000;

        // Создание сокета: IPv4, потоковый (TCP), протокол TCP
        Socket listener = new Socket(AddressFamily.InterNetwork,
                                     SocketType.Stream,
                                     ProtocolType.Tcp);

        // Привязывание к порту на всех сетевых интерфейсах машины
        listener.Bind(new IPEndPoint(IPAddress.Any, port));

        // Начинает слушать, очередь ожидания — 10 клиентов
        listener.Listen(10);
        Console.WriteLine($"Сервер запущен, порт {port}. Ожидаю клиентов...");

        while (true) // сервер работает бесконечно, обслуживая клиентов по очереди
        {
            // блокируется здесь, пока кто-то не подключится
            Socket client = listener.Accept();

            // Узнаёт IP:порт подключившегося клиента 
            string clientAddress = client.RemoteEndPoint.ToString();

            // Буфер под входящие байты
            byte[] buffer = new byte[1024];
            int received = client.Receive(buffer); // сколько байт реально пришло

            // Байты -> строка (только received байт, не весь буфер)
            string message = Encoding.UTF8.GetString(buffer, 0, received);
            Console.WriteLine($"В {DateTime.Now:HH:mm} от [{clientAddress}] получена строка: {message}");

            // Формирование ответа и отправка
            string reply = "Привет, клиент!";
            client.Send(Encoding.UTF8.GetBytes(reply));

            // Закрытие соединения с этим клиентом
            client.Shutdown(SocketShutdown.Both); // запрет на приём/отправку
            client.Close();                       // освобождение сокета
        }
    }
}
*/