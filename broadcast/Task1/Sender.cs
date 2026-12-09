using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Sender
{
    static void Main()
    {
        // Создание UdpClient без привязки к порту.
        // ОС автоматически выделит случайный локальный порт для исходящих пакетов.
        using var udp = new UdpClient();

        // Установка таймаута приёма ответа (5 секунд).
        // Если сервер не ответит за это время, Receive выбросит SocketException.
        udp.Client.ReceiveTimeout = 5000;

        // Определение адреса получателя: localhost (127.0.0.1), порт 7000.
        // Это суть unicast — точное указание, кому доставить пакет.
        var remoteEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7000);

        // Подготовка сообщения для отправки.
        string message = "Привет!";
        byte[] sendBytes = Encoding.UTF8.GetBytes(message);

        // Отправка датаграммы. UDP не требует предварительного соединения.
        // Метод Send просто "выстреливает" пакетом по указанному адресу.
        udp.Send(sendBytes, sendBytes.Length, remoteEndPoint);
        Console.WriteLine($"Unicast отправлен на {remoteEndPoint}: {message}");

        try
        {
            // Ожидание ответа от сервера. receiveEndPoint получит адрес источника ответа.
            IPEndPoint receiveEndPoint = new IPEndPoint(IPAddress.Any, 0);
            byte[] responseBytes = udp.Receive(ref receiveEndPoint);
            string response = Encoding.UTF8.GetString(responseBytes);

            Console.WriteLine($"Ответ сервера: {response}");
        }
        catch (SocketException ex) when (ex.SocketErrorCode == SocketError.TimedOut)
        {
            // Таймаут истёк — сервер не ответил вовремя.
            Console.WriteLine("Ошибка: сервер не ответил за 5 секунд.");
        }
    }
}