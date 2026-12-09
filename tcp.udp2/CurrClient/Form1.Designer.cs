namespace CurrClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblIp = new System.Windows.Forms.Label();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblFrom = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.btnRequest = new System.Windows.Forms.Button();
            this.btnBye = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // lblIp/txtIp
            this.lblIp.AutoSize = true; this.lblIp.Location = new System.Drawing.Point(12, 15); this.lblIp.Text = "IP:";
            this.txtIp.Location = new System.Drawing.Point(45, 12); this.txtIp.Size = new System.Drawing.Size(100, 20); this.txtIp.Text = "127.0.0.1";
            // lblPort/txtPort
            this.lblPort.AutoSize = true; this.lblPort.Location = new System.Drawing.Point(155, 15); this.lblPort.Text = "Порт:";
            this.txtPort.Location = new System.Drawing.Point(195, 12); this.txtPort.Size = new System.Drawing.Size(50, 20); this.txtPort.Text = "11000";
            // lblLogin/txtLogin
            this.lblLogin.AutoSize = true; this.lblLogin.Location = new System.Drawing.Point(12, 45); this.lblLogin.Text = "Логин:";
            this.txtLogin.Location = new System.Drawing.Point(60, 42); this.txtLogin.Size = new System.Drawing.Size(100, 20); this.txtLogin.Text = "admin";
            // lblPass/txtPass
            this.lblPass.AutoSize = true; this.lblPass.Location = new System.Drawing.Point(170, 45); this.lblPass.Text = "Пароль:";
            this.txtPass.Location = new System.Drawing.Point(225, 42); this.txtPass.Size = new System.Drawing.Size(100, 20); this.txtPass.Text = "12345";
            // btnConnect
            this.btnConnect.Location = new System.Drawing.Point(335, 10); this.btnConnect.Size = new System.Drawing.Size(120, 52);
            this.btnConnect.Text = "Подключиться\r\nи войти";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // lblFrom/txtFrom
            this.lblFrom.AutoSize = true; this.lblFrom.Location = new System.Drawing.Point(12, 75); this.lblFrom.Text = "Из:";
            this.txtFrom.Location = new System.Drawing.Point(45, 72); this.txtFrom.Size = new System.Drawing.Size(80, 20); this.txtFrom.Text = "USD";
            // lblTo/txtTo
            this.lblTo.AutoSize = true; this.lblTo.Location = new System.Drawing.Point(135, 75); this.lblTo.Text = "В:";
            this.txtTo.Location = new System.Drawing.Point(160, 72); this.txtTo.Size = new System.Drawing.Size(80, 20); this.txtTo.Text = "EUR";
            // btnRequest
            this.btnRequest.Location = new System.Drawing.Point(250, 70); this.btnRequest.Size = new System.Drawing.Size(100, 25);
            this.btnRequest.Text = "Запросить курс"; this.btnRequest.Enabled = false;
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);
            // btnBye
            this.btnBye.Location = new System.Drawing.Point(360, 70); this.btnBye.Size = new System.Drawing.Size(95, 25);
            this.btnBye.Text = "Отключиться"; this.btnBye.Enabled = false;
            this.btnBye.Click += new System.EventHandler(this.btnBye_Click);
            // txtLog
            this.txtLog.Location = new System.Drawing.Point(12, 105); this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true; this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(443, 200);
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(467, 317);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnBye);
            this.Controls.Add(this.btnRequest);
            this.Controls.Add(this.txtTo); this.Controls.Add(this.lblTo);
            this.Controls.Add(this.txtFrom); this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.txtPass); this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtLogin); this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtPort); this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtIp); this.Controls.Add(this.lblIp);
            this.Name = "Form1";
            this.Text = "Клиент курсов валют";
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblIp, lblPort, lblLogin, lblPass, lblFrom, lblTo;
        private System.Windows.Forms.TextBox txtIp, txtPort, txtLogin, txtPass, txtFrom, txtTo, txtLog;
        private System.Windows.Forms.Button btnConnect, btnRequest, btnBye;
    }
}