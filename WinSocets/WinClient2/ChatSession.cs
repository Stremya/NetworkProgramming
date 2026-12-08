using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

public class ChatSession
{
    private Socket _socket;

    // Событие, которое подписывается UI, когда пришло сообщение
    public event Action<string> OnMessageReceived;

    // Событие об ошибке или закрытии соединения
    public event Action<string> OnConnectionClosed;

    public bool IsConnected => _socket != null && _socket.Connected;

    // Подключение клиента к серверу
    public async Task ConnectAsClientAsync(string ip, int port)
    {
        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        await _socket.ConnectAsync(IPAddress.Parse(ip), port);
        StartReceivingLoop();
    }

    // Сервер принимает соединение
    public void AcceptFromListener(Socket acceptedSocket)
    {
        _socket = acceptedSocket;
        StartReceivingLoop();
    }

    private async void StartReceivingLoop()
    {
        byte[] buffer = new byte[1024];
        try
        {
            while (_socket.Connected)
            {
                int bytes = await _socket.ReceiveAsync(new ArraySegment<byte>(buffer), SocketFlags.None);
                if (bytes > 0)
                {
                    string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                    OnMessageReceived?.Invoke(msg);

                    // Если пришло Bye, закрытие соединения
                    if (msg.Trim().Equals("Bye", StringComparison.OrdinalIgnoreCase))
                    {
                        Disconnect();
                        break;
                    }
                }
                else
                {
                    // 0 байт означает, что удаленная сторона закрыла соединение
                    throw new Exception("Соединение разорвано удаленной стороной.");
                }
            }
        }
        catch (Exception ex)
        {
            OnConnectionClosed?.Invoke(ex.Message);
            Disconnect();
        }
    }

    public async Task SendMessageAsync(string text)
    {
        if (!IsConnected) throw new InvalidOperationException("Нет соединения");
        await _socket.SendAsync(Encoding.UTF8.GetBytes(text), SocketFlags.None);
    }

    public void Disconnect()
    {
        if (_socket != null)
        {
            try { _socket.Shutdown(SocketShutdown.Both); } catch { }
            _socket.Close();
            _socket = null;
        }
    }
}