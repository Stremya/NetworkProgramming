using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GenServer.NetworkLogic 
{
    public class UserSession
    {
        private Socket _socket;
        public string Username { get; private set; }
        public int NumbersGeneratedCount { get; private set; } = 0;

        // События для UI
        public event Action<string> OnMessageReceived;
        public event Action<string> OnDisconnected;

        public bool IsAuthenticated { get; private set; } = false;

        public void Attach(Socket socket)
        {
            _socket = socket;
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
                    if (bytes <= 0) break;

                    string rawMsg = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();

                    

                    ProcessCommand(rawMsg);
                }
            }
            catch (Exception ex)
            {
                OnDisconnected?.Invoke($"Ошибка сокета: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }

        private void ProcessCommand(string commandLine)
        {
            var parts = commandLine.Split(':');
            if (parts.Length < 1) return;

            string cmd = parts[0].ToUpper();

            switch (cmd)
            {
                case "LOGIN":
                    if (parts.Length >= 3)
                        Authenticate(parts[1], parts[2]);
                    else
                        SendResponse("ERROR:Неверный формат логина");
                    break;

                case "GET_NUMBERS":
                    if (!IsAuthenticated)
                    {
                        SendResponse("ERROR:Требуется авторизация");
                        return;
                    }

                    int count = 1;
                    if (parts.Length > 1 && int.TryParse(parts[1], out count))
                    {
                        GenerateNumbers(count);
                    }
                    else
                    {
                        SendResponse("ERROR:Неверное количество чисел");
                    }
                    break;

                case "BYE":
                    OnDisconnected?.Invoke("Клиент отключился вручную");
                    Disconnect();
                    break;
            }
        }

        private void Authenticate(string user, string pass)
        {
            var validUsers = new Dictionary<string, string>
            {
                { "admin", "12345" },
                { "guest", "password" }
            };

            if (validUsers.ContainsKey(user) && validUsers[user] == pass)
            {
                Username = user;
                IsAuthenticated = true;
                SendResponse($"SUCCESS:Авторизован как {user}. Готов выдавать числа.");
            }
            else
            {
                SendResponse("ERROR:Неверный логин или пароль");
            }
        }

        private void GenerateNumbers(int requestedCount)
        {
            const int MAX_LIMIT_PER_USER = 100;

            if (NumbersGeneratedCount + requestedCount > MAX_LIMIT_PER_USER)
            {
                int remaining = MAX_LIMIT_PER_USER - NumbersGeneratedCount;
                if (remaining <= 0)
                {
                    SendResponse("ERROR:Лимит исчерпан. Соединение закрывается.");
                    Disconnect(); 
                    return;
                }
                else
                {
                    requestedCount = remaining;
                    SendResponse($"WARNING:Выдан остаток ({requestedCount}). Лимит достигнут после этого запроса.");
                }
            }

            Random rnd = new Random();
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < requestedCount; i++)
            {
                sb.Append(rnd.Next(1, 100));
                if (i < requestedCount - 1) sb.Append(", ");
            }

            NumbersGeneratedCount += requestedCount;

            SendResponse($"NUMBERS:{sb.ToString()}|TotalUsed:{NumbersGeneratedCount}/{MAX_LIMIT_PER_USER}");
        }

        public void SendResponse(string message)
        {
            if (_socket != null && _socket.Connected)
            {
                _ = _socket.SendAsync(Encoding.UTF8.GetBytes(message), SocketFlags.None);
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