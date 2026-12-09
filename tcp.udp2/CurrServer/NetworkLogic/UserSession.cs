using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CurrServer.NetworkLogic 
{
    public class UserSession
    {
        private Socket _socket;
        private Random _rnd = new Random();

        public string Username { get; private set; }
        public bool IsAuthenticated { get; private set; }
        public int RequestsCount { get; private set; }
        public DateTime ConnectedAt { get; private set; }
        public List<string> RequestedPairs { get; private set; } = new List<string>();

        public event Action<UserSession, string> OnMessageReceived;
        public event Action<UserSession, string> OnDisconnected;

        public Func<string, string, double> RateProvider;
        public Dictionary<string, string> ValidUsers { get; set; }
        public int MaxRequestsPerUser { get; set; } = 10;

        public void Attach(Socket socket)
        {
            _socket = socket;
            ConnectedAt = DateTime.Now;
            StartReceivingLoop();
        }

        private async void StartReceivingLoop()
        {
            byte[] buffer = new byte[1024];
            try
            {
                while (_socket != null && _socket.Connected)
                {
                    int bytes = await _socket.ReceiveAsync(new ArraySegment<byte>(buffer), SocketFlags.None);
                    if (bytes <= 0) break;
                    string raw = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();
                    ProcessCommand(raw);
                }
            }
            catch (Exception ex)
            {
                OnDisconnected?.Invoke(this, $"Ошибка сокета: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        private void ProcessCommand(string line)
        {
            var parts = line.Split(':');
            string cmd = parts.Length > 0 ? parts[0].ToUpper() : "";

            switch (cmd)
            {
                case "LOGIN":
                    if (parts.Length >= 3) Authenticate(parts[1], parts[2]);
                    else Send("ERROR:Неверный формат LOGIN:user:pass");
                    break;

                case "RATE":
                    if (!IsAuthenticated) { Send("ERROR:Требуется авторизация"); return; }

                    if (RequestsCount >= MaxRequestsPerUser)
                    {
                        Send($"ERROR:Лимит запросов ({MaxRequestsPerUser}) исчерпан. Соединение закрывается.");
                        OnDisconnected?.Invoke(this, "Лимит запросов достигнут");
                        Disconnect();
                        return;
                    }

                    if (parts.Length >= 3)
                    {
                        string from = parts[1].ToUpper();
                        string to = parts[2].ToUpper();
                        double rate = RateProvider?.Invoke(from, to) ?? 0;
                        if (rate == 0)
                            Send($"ERROR:Пара {from}->{to} не найдена");
                        else
                        {
                            RequestsCount++;
                            RequestedPairs.Add($"{from}->{to}={rate:F4}");
                            Send($"RATE:{from} {to} {rate:F4}|Used:{RequestsCount}/{MaxRequestsPerUser}");
                        }
                    }
                    else Send("ERROR:Формат RATE:USD EUR");
                    break;

                case "BYE":
                    OnDisconnected?.Invoke(this, "Клиент сказал Bye");
                    Disconnect();
                    break;

                default:
                    Send("ERROR:Неизвестная команда");
                    break;
            }
        }

        private void Authenticate(string user, string pass)
        {
            if (ValidUsers != null && ValidUsers.TryGetValue(user, out string storedPass) && storedPass == pass)
            {
                Username = user;
                IsAuthenticated = true;
                Send($"SUCCESS:Привет, {user}. Готов выдавать курсы.");
            }
            else
            {
                Send("ERROR:Неверный логин или пароль");
            }
        }

        public void Send(string message)
        {
            if (_socket != null && _socket.Connected)
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                _ = _socket.SendAsync(new ArraySegment<byte>(data), SocketFlags.None);
            }
        }

        public void Disconnect()
        {
            if (_socket != null)
            {
                try { _socket.Shutdown(SocketShutdown.Both); } catch { }
                _socket.Close();
                _socket = null;
            }
            IsAuthenticated = false;
        }
    }
}