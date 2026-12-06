/*
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Client
{
    static async Task Main() // Main стал async и возвращает Task — точка входа теперь асинхронная
    {
        const int port = 11000;

        Socket listener = new Socket(AddressFamily.InterNetwork,
                                     SocketType.Stream,
                                     ProtocolType.Tcp);
        listener.Bind(new IPEndPoint(IPAddress.Any, port));
        listener.Listen(10);
        Console.WriteLine($"Сервер запущен, порт {port}. Ожидаю клиентов...");

        while (true)
        {
            // Ожидание клиента не блокируя поток: поток свободен, а когда клиент
            // подключится, выполнение вернётся на эту строку
            Socket client = await listener.AcceptAsync();

            // Начало обслуживания клиента "в фоне" и сразу возвращение в цикл
            // за следующим клиентом. "_ =" означает "сознательно не жду завершение"
            _ = HandleClientAsync(client);
        }
    }

    // Общение с одним конкретным клиентом вынесено в отдельный async-метод
    static async Task HandleClientAsync(Socket client)
    {
        try
        {
            string clientAddress = client.RemoteEndPoint.ToString();

            byte[] buffer = new byte[1024];
            // Асинхронно читает байты; ArraySegment — "обёртка" над куском массива,
            // её требует эта перегрузка метода
            int received = await client.ReceiveAsync(new ArraySegment<byte>(buffer),
                                                     SocketFlags.None);

            string message = Encoding.UTF8.GetString(buffer, 0, received);
            Console.WriteLine($"В {DateTime.Now:HH:mm} от [{clientAddress}] получена строка: {message}");

            string reply = "Привет, клиент!";
            await client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(reply)),
                                   SocketFlags.None);

            client.Shutdown(SocketShutdown.Both);
            client.Close();
        }
        catch (Exception ex)
        {
            // Если клиент аварийно отключился, ReceiveAsync бросит исключение.
            // Ловим его здесь, чтобы не уронить весь сервер
            Console.WriteLine($"Ошибка клиента: {ex.Message}");
            client.Close();
        }
    }
}
*/