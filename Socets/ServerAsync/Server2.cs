using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Server2
{
    static async Task Main()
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
            Socket client = await listener.AcceptAsync();
            _ = HandleClientAsync(client); // обслуживание в фоне
        }
    }

    static async Task HandleClientAsync(Socket client)
    {
        try
        {
            byte[] buffer = new byte[1024];
            int received = await client.ReceiveAsync(new ArraySegment<byte>(buffer),
                                                     SocketFlags.None);
            string request = Encoding.UTF8.GetString(buffer, 0, received)
                                      .Trim()
                                      .ToLower();

            string response;
            if (request == "time")
                response = DateTime.Now.ToString("HH:mm:ss");
            else if (request == "date")
                response = DateTime.Now.ToString("dd.MM.yyyy");
            else
                response = "Неизвестный запрос";

            Console.WriteLine($"Клиент запросил: \"{request}\" -> отправляю: {response}");

            await client.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(response)),
                                   SocketFlags.None);

            client.Shutdown(SocketShutdown.Both);
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка клиента: {ex.Message}");
            client.Close();
        }
    }
}