using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CurrClient.NetworkLogic;

namespace CurrClient
{
    public partial class Form1 : Form
    {
        private Socket _socket;
        private UserSession _session;

        public Form1()
        {
            InitializeComponent();
        }

        private void Append(string msg)
        {
            txtLog.AppendText($"{DateTime.Now:HH:mm:ss} | {msg}{Environment.NewLine}");
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!IPAddress.TryParse(txtIp.Text.Trim(), out IPAddress ip)) { MessageBox.Show("Неверный IP"); return; }
            if (!int.TryParse(txtPort.Text.Trim(), out int port)) { MessageBox.Show("Неверный порт"); return; }

            try
            {
                _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                await _socket.ConnectAsync(ip, port);
                Append("Соединение установлено.");

                _session = new UserSession();
                _session.OnMessageReceived += HandleResponse;
                _session.OnDisconnected += (s, err) => Invoke((MethodInvoker)(() => { Append($"Разрыв: {err}"); ResetUi(); }));
                _session.Attach(_socket);

                string loginCmd = $"LOGIN:{txtLogin.Text.Trim()}:{txtPass.Text.Trim()}";
                await _socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(loginCmd)), SocketFlags.None);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); ResetUi(); }
        }

        private void HandleResponse(UserSession s, string resp)
        {
            Invoke((MethodInvoker)(() =>
            {
                if (resp.StartsWith("SUCCESS"))
                {
                    Append(resp);
                    btnRequest.Enabled = true;
                    btnBye.Enabled = true;
                    btnConnect.Enabled = false;
                }
                else if (resp.StartsWith("RATE"))
                {
                    Append($"Ответ сервера: {resp}");
                }
                else
                {
                    Append(resp);
                    if (resp.Contains("Лимит") || resp.Contains("максимальной нагрузкой")) ResetUi();
                }
            }));
        }

        private async void btnRequest_Click(object sender, EventArgs e)
        {
            string from = txtFrom.Text.Trim().ToUpper();
            string to = txtTo.Text.Trim().ToUpper();
            string cmd = $"RATE:{from} {to}".Replace(' ', ':');
            Append($">>> Запрос: {from} -> {to}");
            await _socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(cmd)), SocketFlags.None);
        }

        private async void btnBye_Click(object sender, EventArgs e)
        {
            Append("> Bye sent.");
            await _socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes("BYE")), SocketFlags.None);
        }

        private void ResetUi()
        {
            btnRequest.Enabled = false;
            btnBye.Enabled = false;
            btnConnect.Enabled = true;
            _socket?.Close();
            _socket = null;
        }
    }
}