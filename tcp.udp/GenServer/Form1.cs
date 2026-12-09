using GenServer.NetworkLogic; 
using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GenServer
{
    public partial class Form1 : Form
    {
        private Socket _listener;
        // Конкурентная коллекция хранит все активные сессии
        private ConcurrentDictionary<Socket, UserSession> _sessions = new ConcurrentDictionary<Socket, UserSession>();
        private CancellationTokenSource _cts;

        public Form1()
        {
            InitializeComponent();
        }

        private void Log(string msg)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => txtLog.AppendText($"{DateTime.Now:HH:mm:ss} | {msg}\n")));
            else
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} | {msg}\n");
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            _cts = new CancellationTokenSource();
            int maxClients = (int)numMaxClients.Value;

            try
            {
                _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _listener.Bind(new IPEndPoint(IPAddress.Any, 11000));
                _listener.Listen(maxClients * 2); // Буфер слушателя чуть больше лимита

                Log($"Сервер запущен. Порт 11000. Макс. клиентов: {maxClients}");

                while (!_cts.Token.IsCancellationRequested)
                {
                    if (_sessions.Count >= maxClients)
                    {
                        Log("!! Достигнут лимит подключений. Ожидаем освобождения слота...");
                        await Task.Delay(1000); 
                        continue;
                    }

                    Socket clientSocket = await _listener.AcceptAsync();

                    UserSession session = new UserSession();

                    session.OnMessageReceived += (m) => Log($"[{clientSocket.RemoteEndPoint}] Получено: {m}");
                    session.OnDisconnected += (reason) => {
                        RemoveSession(session);
                        Log($"[{clientSocket.RemoteEndPoint}] Отключен: {reason}. Активных: {_sessions.Count}");
                    };

                    if (_sessions.TryAdd(clientSocket, session))
                    {
                        Log($"Новое подключение: {clientSocket.RemoteEndPoint}. Всего: {_sessions.Count}");

                        session.Attach(clientSocket);
                    }
                    else
                    {
                        clientSocket.Close(); 
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Критическая ошибка: {ex.Message}");
            }
        }

        private void RemoveSession(UserSession session)
        {
            foreach (var pair in _sessions)
            {
                if (pair.Value == session)
                {
                    _sessions.TryRemove(pair.Key, out _);
                    break;
                }
            }
        }
    }
}