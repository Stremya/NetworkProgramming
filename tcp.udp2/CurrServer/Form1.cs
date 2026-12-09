using CurrServer.NetworkLogic;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrServer
{
    public partial class Form1 : Form
    {
        private Socket _listener;
        private ConcurrentDictionary<Socket, UserSession> _sessions = new ConcurrentDictionary<Socket, UserSession>();
        private Dictionary<(string From, string To), double> _rates = new Dictionary<(string, string), double>();
        private Dictionary<string, string> _users = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();

            // Стартовые курсы
            _rates[("USD", "EUR")] = 0.92;
            _rates[("EUR", "USD")] = 1.09;
            _rates[("USD", "RUB")] = 91.5;
            _rates[("RUB", "USD")] = 0.0109;
            RefreshRatesList();

            // Стартовый пользователь 
            _users["admin"] = "12345";
        }

        private void Log(string msg)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action(() => txtLog.AppendText($"{DateTime.Now:HH:mm:ss} | {msg}{Environment.NewLine}")));
            else
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} | {msg}{Environment.NewLine}");
        }

        private void RefreshRatesList()
        {
            lstRates.Items.Clear();
            foreach (var kv in _rates)
            {
                var item = new ListViewItem(kv.Key.From);
                item.SubItems.Add(kv.Key.To);
                item.SubItems.Add(kv.Value.ToString("F4"));
                lstRates.Items.Add(item);
            }
        }

        private void UpdateSessionsList()
        {
            lstSessions.BeginUpdate();
            lstSessions.Items.Clear();
            foreach (var s in _sessions.Values)
            {
                string addr = "?";
                try { addr = s.Username; } catch { }
                lstSessions.Items.Add($"{addr} | вошёл {s.ConnectedAt:HH:mm:ss} | запросов {s.RequestsCount} | пары: {(s.RequestedPairs.Count > 0 ? string.Join(", ", s.RequestedPairs) : "-")}");
            }
            lstSessions.EndUpdate();
        }

        private double GetRate(string from, string to)
        {
            return _rates.TryGetValue((from.ToUpper(), to.ToUpper()), out double r) ? r : 0;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            int maxClients = (int)numMaxClients.Value;
            int maxReq = (int)numMaxRequests.Value;

            try
            {
                _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _listener.Bind(new IPEndPoint(IPAddress.Any, 11000));
                _listener.Listen(maxClients * 2);
                btnStart.Enabled = false;
                Log($"Сервер запущен. Порт 11000. Макс. клиентов: {maxClients}, макс. запросов/клиент: {maxReq}");

                while (true)
                {
                    if (_sessions.Count >= maxClients)
                    {
                        Socket temp = await _listener.AcceptAsync();
                        byte[] busyMsg = Encoding.UTF8.GetBytes("ERROR:Сервер под максимальной нагрузкой. Попробуйте через минуту.");
                        await temp.SendAsync(new ArraySegment<byte>(busyMsg), SocketFlags.None);
                        temp.Shutdown(SocketShutdown.Both);
                        temp.Close();
                        Log("Отказано в подключении: достигнут лимит клиентов");
                        continue;
                    }

                    Socket clientSocket = await _listener.AcceptAsync();
                    var session = new UserSession
                    {
                        RateProvider = GetRate,
                        ValidUsers = _users,
                        MaxRequestsPerUser = maxReq
                    };

                    session.OnMessageReceived += (s, m) =>
                    {
                        Log($"[{Remote(s)}] -> {m}");
                        UpdateSessionsList();
                    };
                    session.OnDisconnected += (s, reason) =>
                    {
                        Log($"[{Remote(s)}] отключён: {reason}. Время: {DateTime.Now:HH:mm:ss}");
                        RemoveSession(s);
                        UpdateSessionsList();
                    };

                    if (_sessions.TryAdd(clientSocket, session))
                    {
                        Log($"Новое подключение: {clientSocket.RemoteEndPoint}");
                        session.Attach(clientSocket);
                        UpdateSessionsList();
                    }
                    else clientSocket.Close();
                }
            }
            catch (Exception ex) { Log($"Критическая ошибка: {ex.Message}"); }
        }

        private string Remote(UserSession s) => s.Username ?? "не авторизован";

        private void RemoveSession(UserSession target)
        {
            foreach (var pair in _sessions)
                if (pair.Value == target) { _sessions.TryRemove(pair.Key, out _); break; }
        }

        private void btnAddRate_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddDialog(_rates, _users))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshRatesList();
                    Log($"Добавлены данные. Курсы: {_rates.Count}, Пользователи: {_users.Count}");
                }
            }
        }
    }
}