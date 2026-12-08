using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinClient
{
    public partial class Form1 : Form
    {
        private Socket socket;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string command = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(command)) return;

            try
            {
                if (socket == null || !socket.Connected)
                {
                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    await socket.ConnectAsync(IPAddress.Loopback, 11000);
                }

                byte[] bytesToSend = Encoding.UTF8.GetBytes(command);
                await socket.SendAsync(new ArraySegment<byte>(bytesToSend), SocketFlags.None);

                byte[] buffer = new byte[1024];
                int received = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), SocketFlags.None);
                string response = Encoding.UTF8.GetString(buffer, 0, received);

                txtResponse.Text = $"Ответ сервера: {response}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка связи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}