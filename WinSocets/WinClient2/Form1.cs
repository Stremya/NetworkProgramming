using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinClient_Advanced
{
    public partial class Form1 : Form
    {
        private ChatSession _session;
        private BotService _bot = new BotService();

        enum ClientRole { Human, Computer }
        private ClientRole _clientRole = ClientRole.Human;

        public Form1()
        {
            InitializeComponent();
            cmbMode.Items.AddRange(new object[] { "Human-Human", "Human-Computer", "Computer-Human", "Computer-Computer" });
            cmbMode.SelectedIndex = 0;
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!IPAddress.TryParse(txtIp.Text, out IPAddress ip))
            {
                MessageBox.Show("Неверный IP");
                return;
            }
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Неверный порт");
                return;
            }

            // Определение роли клиента
            string mode = cmbMode.SelectedItem.ToString();
            if (mode.StartsWith("Human")) _clientRole = ClientRole.Human;
            else _clientRole = ClientRole.Computer;

            lstMessages.Items.Clear();
            lstMessages.Items.Add("Подключение...");

            _session = new ChatSession();
            _session.OnMessageReceived += Session_OnMessageReceived;
            _session.OnConnectionClosed += Session_OnConnectionClosed;

            try
            {
                await _session.ConnectAsClientAsync(txtIp.Text, port);
                lstMessages.Items.Add("Успешно подключено!");
                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }

        private void Session_OnMessageReceived(string message)
        {
            Invoke((MethodInvoker)delegate {
                lstMessages.Items.Add($"[Сервер]: {message}");

                if (message.Trim().Equals("Bye", StringComparison.OrdinalIgnoreCase))
                {
                    lstMessages.Items.Add("Сервер сказал Bye. Закрытие.");
                    Cleanup();
                    return;
                }

                if (_clientRole == ClientRole.Computer)
                {
                    string reply = _bot.GetRandomResponse();
                    lstMessages.Items.Add($"[Клиент-Бот]: {reply}");
                    _ = _session.SendMessageAsync(reply);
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
                lstMessages.Items.Add($"Отключено: {error}");
                Cleanup();
            });
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (_session == null || !_session.IsConnected) return;

            string msg = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;

            lstMessages.Items.Add($"[Вы]: {msg}");
            await _session.SendMessageAsync(msg);
            txtInput.Clear();

            if (msg.Equals("Bye", StringComparison.OrdinalIgnoreCase))
            {
                Cleanup();
            }
        }

        private void Cleanup()
        {
            _session?.Disconnect();
            _session = null;
            btnConnect.Enabled = true;
        }
    }
}