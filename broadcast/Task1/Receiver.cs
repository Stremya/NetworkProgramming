using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Receiver
{
    static void Main()
    {
        // Создание UdpClient и привязка к порту 7000.
        // Теперь этот сокет будет слушать входящие UDP-датаграммы на порту 7000.
        using var udp = new UdpClient(7000);

        Console.WriteLine("Сервер слушает порт 7000...");

        // IPEndPoint для хранения адреса отправителя.
        // IPAddress.Any + порт 0 — это "пустая" заготовка, Receive заполнит её реальными данными.
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

        // Receive блокирует поток до получения пакета.
        // Возвращает массив байтов и через ref записывает адрес отправителя в remoteEndPoint.
        byte[] receivedBytes = udp.Receive(ref remoteEndPoint);

        // Декодировка байт обратно в строку (UTF-8).
        string message = Encoding.UTF8.GetString(receivedBytes);

        // Вывод полученного сообщения с указанием IP и порта отправителя.
        Console.WriteLine($"Получено от {remoteEndPoint} → {message}");

        // Формирование ответа сервера.
        string response = "Сообщение получено.";
        byte[] responseBytes = Encoding.UTF8.GetBytes(response);

        // Отправка ответа обратно тому же отправителю (unicast в обратном направлении).
        // Send принимает данные, их длину и целевой endpoint.
        udp.Send(responseBytes, responseBytes.Length, remoteEndPoint);

        Console.WriteLine("Ответ отправлен. Завершение работы.");
    }
}