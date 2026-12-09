using System;
using System.Drawing;
using System.Net.Http; // Нужен для HTTP запросов
using System.Text.Json; // Для парсинга ответа random.org
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiceApp
{
    public partial class Form1 : Form
    {
        // === НАСТРОЙКИ ===
        private const string ApiKey = "YOUR_API_KEY_HERE"; 
        private readonly HttpClient _httpClient = new HttpClient();

        // Состояние игры
        private int _playerScore = 0;
        private int _computerScore = 0;
        private bool _isPlayerTurn = true;
        private GameMode _currentMode = GameMode.PlayerVsComputer;

        enum GameMode { PlayerVsPlayer, PlayerVsComputer }

        // Элементы интерфейса 
        private PictureBox _picBoxDie;
        private Label _lblStatus;
        private Button _btnRoll;
        private Timer _animTimer;
        private int _animationFrame = 0;

        public Form1()
        {
            InitializeComponentUI();
            SetupAnimation();
        }

        // --- ИНИЦИАЛИЗАЦИЯ ИНТЕРФЕЙСА ---
        private void InitializeComponentUI()
        {
            this.Text = "Игра в Кости (Random.org)";
            this.Size = new Size(400, 300);

            // Кубик
            _picBoxDie = new PictureBox
            {
                Location = new Point(150, 50),
                Size = new Size(100, 100),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ImageLayout = PictureBoxSizeMode.Zoom
            };
            this.Controls.Add(_picBoxDie);

            // Статус
            _lblStatus = new Label
            {
                Location = new Point(20, 160),
                AutoSize = false,
                Size = new Size(360, 50),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12, FontStyle.Bold)
            };
            this.Controls.Add(_lblStatus);

            // Кнопка Бросить
            _btnRoll = new Button
            {
                Text = "Бросить кубик",
                Location = new Point(150, 220),
                Size = new Size(100, 30)
            };
            _btnRoll.Click += BtnRoll_Click;
            this.Controls.Add(_btnRoll);

            // Выбор режима 
            var cmbMode = new ComboBox { Location = new Point(20, 20), Width = 150 };
            cmbMode.Items.AddRange(new object[] { "Человек vs Компьютер", "Человек vs Человек" });
            cmbMode.SelectedIndex = 0;
            cmbMode.SelectedIndexChanged += (s, e) => {
                _currentMode = cmbMode.SelectedIndex == 0 ? GameMode.PlayerVsComputer : GameMode.PlayerVsPlayer;
                ResetGame();
            };
            this.Controls.Add(cmbMode);
        }

        private void SetupAnimation()
        {
            _animTimer = new Timer { Interval = 100 }; // Каждые 100 мс кадр
            _animTimer.Tick += AnimTimer_Tick;
        }

        // --- ЛОГИКА АНИМАЦИИ ---
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            _animationFrame++;

            Random rndVisual = new Random();
            DrawDieFace(rndVisual.Next(1, 7));

            if (_animationFrame > 10) 
            {
                _animTimer.Stop();
                _animationFrame = 0;

                PerformRealRollAsync().Wait();
            }
        }

        private void BtnRoll_Click(object sender, EventArgs e)
        {
            if (_animTimer.Enabled) return; 

            _btnRoll.Enabled = false;
            _lblStatus.Text = "Кубик крутится...";
            _animTimer.Start();
        }

        // --- ЛОГИКА ИГРЫ И HTTP ЗАПРОС ---
        private async Task PerformRealRollAsync()
        {
            try
            {
                string url = $"https://api.random.org/json-rpc/2/invoke?jsonrpc=2.0&id=1&method=generateIntegers&params={{\"apiKey\":\"{ApiKey}\",\"n\":1,\"min\":1,\"max\":6,\"replacement\":true}}";

                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode(); 

                string jsonContent = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(jsonContent))
                {
                    int diceValue = doc.RootElement
                                        .GetProperty("result")
                                        .GetProperty("random")
                                        .GetProperty("data")[0]
                                        .GetInt32();

                    ProcessDiceResult(diceValue);
                }
            }
            catch (Exception ex)
            {
                _lblStatus.Text = $"Ошибка сети/API: {ex.Message}";
                MessageBox.Show($"Не удалось получить число.\nПроверьте интернет и правильность API Key.\n\nДетали: {ex.Message}", "Ошибка");
            }
            finally
            {
                _btnRoll.Enabled = true;
            }
        }

        private void ProcessDiceResult(int value)
        {
            DrawDieFace(value);

            if (_isPlayerTurn)
            {
                _playerScore += value;
                _lblStatus.Text = $"Выпало: {value}. Ваш счет: {_playerScore}";
            }
            else
            {
                _computerScore += value;
                _lblStatus.Text = $"Выпало: {value}. Счет компьютера: {_computerScore}";
            }

            if (_currentMode == GameMode.PlayerVsComputer)
            {
                if (_isPlayerTurn)
                {
                    _isPlayerTurn = false;
                    Task.Delay(1000).ContinueWith(t => ComputerMove());
                }
                else
                {
                    _isPlayerTurn = true; 
                }
            }
            else
            {
                _isPlayerTurn = !_isPlayerTurn;
                _lblStatus.Text += $"\nХод переходит к {(_isPlayerTurn ? "Игроку 1" : "Игроку 2")}";
            }
        }

        private void ComputerMove()
        {
            _lblStatus.Text = "Компьютер думает...";
            _animTimer.Start(); 
        }

        private void ResetGame()
        {
            _playerScore = 0;
            _computerScore = 0;
            _isPlayerTurn = true;
            _lblStatus.Text = "Новая игра. Ход Игрока.";
            DrawDieFace(1); 
        }

        // --- ВИЗУАЛИЗАЦИЯ КУБИКА ---
        private void DrawDieFace(int number)
        {
            Bitmap bmp = new Bitmap(100, 100);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.DrawRectangle(Pens.Black, 0, 0, 99, 99); 

            Pen dotPen = new Pen(Color.Red, 10); 

            float cx = 50, cy = 50;
            float offset = 25;

            switch (number)
            {
                case 1:
                    g.FillEllipse(dotPen.Brush, cx - 5, cy - 5, 10, 10);
                    break;
                case 2:
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy + offset - 5, 10, 10);
                    break;
                case 3:
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx - 5, cy - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy + offset - 5, 10, 10);
                    break;
                case 4:
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy + offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy + offset - 5, 10, 10);
                    break;
                case 5:
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx - 5, cy - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy + offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy + offset - 5, 10, 10);
                    break;
                case 6:
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy - offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx - offset - 5, cy + offset - 5, 10, 10);
                    g.FillEllipse(dotPen.Brush, cx + offset - 5, cy + offset - 5, 10, 10);
                    break;
            }

            g.Dispose();
            _picBoxDie.Image = bmp;
        }
    }
}