using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks; // Нужен для async/await
using System.Windows.Forms;

namespace WinServer
{
    public partial class Form1 : Form
    {
        private Socket listener;

        public Form1()
        {
            InitializeComponent();
        }

        private void Log(string message)
        {
            // Потокобезопасный вывод текста в TextBox из другого потока
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => txtLog.AppendText(message + Environment.NewLine)));
            }
            else
            {
                txtLog.AppendText(message + Environment.NewLine);
            }
        }

        private async void btnStartListen_Click(object sender, EventArgs e)
        {
            const int port = 11001;

            try
            {
                listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                listener.Bind(new IPEndPoint(IPAddress.Any, port));
                listener.Listen(10);

                Log($"Сервер запущен на порту {port}...");

                while (true)
                {
                    // Асинхронное ожидание клиента
                    Socket client = await listener.AcceptAsync();

                    // Обработка клиента в фоне
                    _ = HandleClientAsync(client);
                }
            }
            catch (Exception ex)
            {
                Log($"Ошибка сервера: {ex.Message}");
            }
        }

        private async Task HandleClientAsync(Socket client)
        {
            try
            {
                byte[] buffer = new byte[1024];
                int received = await client.ReceiveAsync(new ArraySegment<byte>(buffer), SocketFlags.None);
                string request = Encoding.UTF8.GetString(buffer, 0, received).Trim().ToLower();

                string response;

                // Логика задания 2: Date/Time или Приветствие (Задание 1)
                if (request == "time")
                    response = DateTime.Now.ToString("HH:mm:ss");
                else if (request == "date")
                    response = DateTime.Now.ToString("dd.MM.yyyy");
                else if (request == "hello") // Для задания 1
                    response = "Привет, клиент!";
                else
                    response = "Неизвестный запрос";

                Log($"Получено: '{request}' -> Ответ: '{response}'");

                // массив байтов в ArraySegment
                byte[] bytesToSend = Encoding.UTF8.GetBytes(response);
                await client.SendAsync(new ArraySegment<byte>(bytesToSend), SocketFlags.None);

                client.Shutdown(SocketShutdown.Both);
                client.Close();
            }
            catch (SocketException)
            {
                // Клиент мог резко закрыть окно
                Log("Клиент отключился.");
            }
        }

    }
}