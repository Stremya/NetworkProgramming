using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GenClient.NetworkLogic; 

namespace GenClient
{
    public partial class Form1 : Form
    {
        private Socket _socket;
        private UserSession _session; 

        public Form1()
        {
            InitializeComponent();
            btnGetNums.Enabled = false;
            btnBye.Enabled = false;
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string ip = txtIp.Text.Trim();
            int port = int.Parse(txtPort.Text);
            string login = txtLogin.Text.Trim();
            string pass = txtPass.Text.Trim();

            rtbOutput.Clear();
            AppendOutput("Подключение к серверу...");

            try
            {
                _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                await _socket.ConnectAsync(IPAddress.Parse(ip), port);

                AppendOutput("Соединение установлено.");

                _session = new UserSession();
                _session.OnMessageReceived += HandleServerResponse;
                _session.OnDisconnected += (err) => {
                    Invoke((MethodInvoker)(() => {
                        AppendOutput($"Разрыв соединения: {err}");
                        ResetUiState();
                    }));
                };

                _session.Attach(_socket);

                await _socket.SendAsync(Encoding.UTF8.GetBytes($"LOGIN:{login}:{pass}"), SocketFlags.None);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка подключения");
                ResetUiState();
            }
        }

        private void HandleServerResponse(string response)
        {
            Invoke((MethodInvoker)(() => {
                if (response.StartsWith("SUCCESS"))
                {
                    AppendOutput(response);
                    btnGetNums.Enabled = true;
                    btnBye.Enabled = true;
                    btnConnect.Enabled = false; 
                }
                else if (response.StartsWith("NUMBERS"))
                {
                    var dataParts = response.Substring(8).Split('|');
                    string numbersList = dataParts[0];
                    string stats = dataParts.Length > 1 ? dataParts[1] : "";

                    AppendOutput($"Числа: {numbersList}");
                    if (!string.IsNullOrEmpty(stats)) AppendOutput($"Статус: {stats}");
                }
                else if (response.StartsWith("ERROR") || response.StartsWith("WARNING"))
                {
                    AppendOutput(response);
                    if (response.Contains("Лимит исчерпан")) ResetUiState();
                }
            }));
        }

        private async void btnGetNums_Click(object sender, EventArgs e)
        {
            int count = (int)numCount.Value;
            AppendOutput($">>> Запрос {count} чисел...");
            await _socket.SendAsync(Encoding.UTF8.GetBytes($"GET_NUMBERS:{count}"), SocketFlags.None);
        }

        private async void btnBye_Click(object sender, EventArgs e)
        {
            AppendOutput("> Bye sent.");
            await _socket.SendAsync(Encoding.UTF8.GetBytes("BYE"), SocketFlags.None);
        }

        private void AppendOutput(string text)
        {
            rtbOutput.AppendText(text + "\n");
            rtbOutput.ScrollToCaret();
        }

        private void ResetUiState()
        {
            btnGetNums.Enabled = false;
            btnBye.Enabled = false;
            btnConnect.Enabled = true;
            _socket?.Close();
            _socket = null;
        }
    }
}