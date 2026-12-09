using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // Создание TcpListener на localhost:8080
        var listener = new TcpListener(IPAddress.Loopback, 8080);
        listener.Start();
        Console.WriteLine("HTTP server started at http://localhost:8080");

        try
        {
            while (true)
            {
                // Ожидание подключения клиента (асинхронно)
                using var client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client); // Обработка в фоне, чтобы не блокировать цикл accept
            }
        }
        finally
        {
            listener.Stop();
        }
    }

    private static async Task HandleClientAsync(TcpClient client)
    {
        using var stream = client.GetStream();
        var requestBuilder = new StringBuilder();
        var buffer = new byte[4096];

        // Чтение запроса, пока не встретится \r\n\r\n 
        string currentChunk;
        do
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0) break; // Клиент закрыл соединение

            currentChunk = Encoding.ASCII.GetString(buffer, 0, bytesRead);
            requestBuilder.Append(currentChunk);
        }
        while (!requestBuilder.ToString().Contains("\r\n\r\n"));

        string fullRequest = requestBuilder.ToString();

        // Разбор первой строки запроса (Request Line)
        string[] lines = fullRequest.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length == 0) return;

        string requestLine = lines[0];
        string[] parts = requestLine.Split(' ');

        string method = parts.Length > 0 ? parts[0] : "";
        string path = parts.Length > 1 ? parts[1] : "/";

        Console.WriteLine($"Received: {method} {path}");

        // Формирование ответа в зависимости от пути
        string status;
        string body;

        if (path == "/hello")
        {
            status = "HTTP/1.1 200 OK\r\n";
            body = "Hello, HTTP!";
        }
        else
        {
            status = "HTTP/1.1 404 Not Found\r\n";
            body = "Not Found";
        }

        // Сборка полного HTTP-ответа
        byte[] bodyBytes = Encoding.UTF8.GetBytes(body);

        string responseHeaders =
            status +
            $"Content-Type: text/plain; charset=utf-8\r\n" +
            $"Content-Length: {bodyBytes.Length}\r\n" +
            "Connection: close\r\n" +
            "\r\n"; // Пустая строка перед телом

        // Отправка заголовка и тела
        await stream.WriteAsync(Encoding.ASCII.GetBytes(responseHeaders));
        await stream.WriteAsync(bodyBytes);

        stream.Close();
    }
}