using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PriceServer.Core 
{
    public class PricingService
    {
        private UdpClient _udp;
        private int _port;

        private Dictionary<string, double> _prices = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "процессор", 45000 },
            { "видеокарта", 89000 },
            { "материнская плата", 15000 },
            { "оперативная память", 7500 },
            { "ssd накопитель", 6000 }
        };

        // Задание 2: лимит запросов за час на клиента (IP)
        private const int MAX_REQUESTS_PER_HOUR = 10;
        private ConcurrentDictionary<string, Queue<DateTime>> _requestHistory = new ConcurrentDictionary<string, Queue<DateTime>>();

        // Задание 3: отслеживание активности клиентов
        private ConcurrentDictionary<string, DateTime> _lastActivity = new ConcurrentDictionary<string, DateTime>();
        private Timer _cleanupTimer;
        private TimeSpan _inactiveTimeout = TimeSpan.FromMinutes(10);

        // События для вывода в консоль/UI
        public event Action<string, string, double?> OnQueryReceived; // ip, partName, price
        public event Action<string, string> OnError;                  // ip, message
        public event Action<string> OnInfo;                           // general info log

        public PricingService(int port)
        {
            _port = port;
            _udp = new UdpClient(port);

            _cleanupTimer = new Timer(CleanupInactiveClients, null, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
        }

        public void StartListening()
        {
            Task.Run(async () =>
            {
                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

                while (true)
                {
                    try
                    {
                        byte[] data = await _udp.ReceiveAsync();
                        string request = Encoding.UTF8.GetString(data.Buffer);
                        string clientIp = data.RemoteEndPoint.Address.ToString();

                        ProcessRequest(clientIp, request);
                    }
                    catch (Exception ex)
                    {
                        OnError?.Invoke("SYSTEM", $"Ошибка приема: {ex.Message}");
                    }
                }
            });
        }

        private void ProcessRequest(string clientIp, string request)
        {
            _lastActivity[clientIp] = DateTime.Now;

            if (!request.StartsWith("GET_PRICE:", StringComparison.OrdinalIgnoreCase))
            {
                SendResponse(clientIp, "ERROR:Неверный формат. Используйте GET_PRICE:<название>");
                return;
            }

            string partName = request.Substring("GET_PRICE:".Length).Trim();

            // Задание 2: Проверка лимита запросов
            if (!CheckRateLimit(clientIp))
            {
                SendResponse(clientIp, "ERROR:Превышен лимит запросов (10 в час). Попробуйте позже.");
                OnError?.Invoke(clientIp, "Лимит запросов превышен");
                return;
            }

            // Поиск цены
            if (_prices.TryGetValue(partName, out double price))
            {
                SendResponse(clientIp, $"PRICE:{partName}:{price:F2}");
                OnQueryReceived?.Invoke(clientIp, partName, price);
            }
            else
            {
                SendResponse(clientIp, $"NOT_FOUND:Такого компонента '{partName}' нет в базе.");
                OnQueryReceived?.Invoke(clientIp, partName, null);
            }
        }

        private bool CheckRateLimit(string clientIp)
        {
            var now = DateTime.Now;
            var history = _requestHistory.GetOrAdd(clientIp, _ => new Queue<DateTime>());

            lock (history)
            {
                while (history.Count > 0 && (now - history.Peek()).TotalHours >= 1)
                {
                    history.Dequeue();
                }

                if (history.Count >= MAX_REQUESTS_PER_HOUR)
                    return false; // Лимит исчерпан

                history.Enqueue(now);
                return true;
            }
        }

        private void CleanupInactiveClients(object state)
        {
            var now = DateTime.Now;
            foreach (var kvp in _lastActivity)
            {
                if ((now - kvp.Value) > _inactiveTimeout)
                {
                    _lastActivity.TryRemove(kvp.Key, out _);
                    _requestHistory.TryRemove(kvp.Key, out _);
                    OnInfo?.Invoke($"Клиент {kvp.Key} удален из списка активных (неактивен > 10 мин).");
                }
            }
        }

        private void SendResponse(string clientIp, string response)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(response);
        }

        public void StartListeningFixed()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        UdpReceiveResult result = await _udp.ReceiveAsync();
                        string request = Encoding.UTF8.GetString(result.Buffer);
                        string clientIp = result.RemoteEndPoint.Address.ToString();

                        ProcessRequestWithEndpoint(result.RemoteEndPoint, request);
                    }
                    catch (Exception ex)
                    {
                        OnError?.Invoke("SYSTEM", $"Ошибка приема: {ex.Message}");
                    }
                }
            });
        }

        private void ProcessRequestWithEndpoint(IPEndPoint clientEp, string request)
        {
            string clientIp = clientEp.Address.ToString();
            _lastActivity[clientIp] = DateTime.Now;

            if (!request.StartsWith("GET_PRICE:", StringComparison.OrdinalIgnoreCase))
            {
                SendResponseToEp(clientEp, "ERROR:Неверный формат.");
                return;
            }

            string partName = request.Substring("GET_PRICE:".Length).Trim();

            if (!CheckRateLimit(clientIp))
            {
                SendResponseToEp(clientEp, "ERROR:Лимит запросов превышен.");
                return;
            }

            if (_prices.TryGetValue(partName, out double price))
            {
                SendResponseToEp(clientEp, $"PRICE:{partName}:{price:F2}");
                OnQueryReceived?.Invoke(clientIp, partName, price);
            }
            else
            {
                SendResponseToEp(clientEp, $"NOT_FOUND:Компонент '{partName}' не найден.");
                OnQueryReceived?.Invoke(clientIp, partName, null);
            }
        }

        private void SendResponseToEp(IPEndPoint ep, string response)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(response);
            _udp.Send(bytes, bytes.Length, ep);
        }

        public void Stop()
        {
            _udp.Close();
            _cleanupTimer.Dispose();
        }
    }
}