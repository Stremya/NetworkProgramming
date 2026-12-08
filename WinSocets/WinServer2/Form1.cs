using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinServer_Advanced
{
    public partial class Form1 : Form
    {
        private Socket _listener;
        private ChatSession _currentSession; // Текущий активный клиент
        private BotService _bot = new BotService();

        enum ServerRole { Human, Computer }
        private ServerRole _serverRole = ServerRole.Human;

        public Form1()
        {
            InitializeComponent();
            cmbMode.Items.AddRange(new object[] { "Human-Human", "Computer-Human", "Computer-Computer" });
            cmbMode.SelectedIndex = 0;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Неверный порт");
                return;
            }

            // Установка роль сервера в зависимости от выбора
            switch (cmbMode.SelectedItem.ToString())
            {
                case "Human-Human": _serverRole = ServerRole.Human; break;
                case "Computer-Human": _serverRole = ServerRole.Computer; break; // Сервер - комп, Клиент - чел
                case "Computer-Computer": _serverRole = ServerRole.Computer; break;
            }

            lstMessages.Items.Clear();
            lstMessages.Items.Add("Сервер запускается...");

            try
            {
                _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _listener.Bind(new IPEndPoint(IPAddress.Any, port));
                _listener.Listen(1); // Очередь 1

                lstMessages.Items.Add($"Жду подключения на порту {port}...");

                // Ожидание первого клиента
                Socket clientSocket = await _listener.AcceptAsync();
                lstMessages.Items.Add("Клиент подключился!");

                _currentSession = new ChatSession();
                _currentSession.OnMessageReceived += Session_OnMessageReceived;
                _currentSession.OnConnectionClosed += Session_OnConnectionClosed;
                _currentSession.AcceptFromListener(clientSocket);


                btnStart.Enabled = false; // Блокировка старт повторно
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Session_OnMessageReceived(string message)
        {
            // Этот метод вызывается из фонового потока сокета
            Invoke((MethodInvoker)delegate {
                lstMessages.Items.Add($"[Клиент]: {message}");

                if (message.Trim().Equals("Bye", StringComparison.OrdinalIgnoreCase))
                {
                    lstMessages.Items.Add("Клиент сказал Bye. Соединение закрывается.");
                    Cleanup();
                    return;
                }

                // Логика ответа сервера
                if (_serverRole == ServerRole.Computer)
                {
                    // Автоматический ответ бота
                    string botReply = _bot.GetRandomResponse();
                    lstMessages.Items.Add($"[Сервер-Бот]: {botReply}");
                    _ = _currentSession.SendMessageAsync(botReply);
                }
                else
                {
                    txtInput.Focus();
                }
            });
        }

        private void Session_OnConnectionClosed(string error)
        {
            Invoke((MethodInvoker)delegate {
                lstMessages.Items.Add($"Соединение разорвано: {error}");
                Cleanup();
            });
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (_currentSession == null || !_currentSession.IsConnected) return;

            string msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            lstMessages.Items.Add($"[Сервер]: {msg}");
            await _currentSession.SendMessageAsync(msg);
            txtInput.Clear();

            if (msg.Equals("Bye", StringComparison.OrdinalIgnoreCase))
            {
                Cleanup();
            }
        }

        private void Cleanup()
        {
            _currentSession?.Disconnect();
            _listener?.Close();
            _currentSession = null;
            _listener = null;
            btnStart.Enabled = true;
            lstMessages.Items.Add("--- Готов к новому подключению ---");
        }
    }
}