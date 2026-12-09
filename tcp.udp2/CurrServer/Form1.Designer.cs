namespace CurrServer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Код конструктора форм
        private void InitializeComponent()
        {
            this.btnStart = new System.Windows.Forms.Button();
            this.numMaxClients = new System.Windows.Forms.NumericUpDown();
            this.lblMaxClients = new System.Windows.Forms.Label();
            this.numMaxRequests = new System.Windows.Forms.NumericUpDown();
            this.lblMaxRequests = new System.Windows.Forms.Label();
            this.lstRates = new System.Windows.Forms.ListView();
            this.colFrom = new System.Windows.Forms.ColumnHeader();
            this.colTo = new System.Windows.Forms.ColumnHeader();
            this.colRate = new System.Windows.Forms.ColumnHeader();
            this.btnAddRate = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lstSessions = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRequests)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 12);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(140, 28);
            this.btnStart.Text = "Запустить сервер";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblMaxClients
            // 
            this.lblMaxClients.AutoSize = true;
            this.lblMaxClients.Location = new System.Drawing.Point(165, 18);
            this.lblMaxClients.Name = "lblMaxClients";
            this.lblMaxClients.Text = "Макс. клиентов:";
            // 
            // numMaxClients
            // 
            this.numMaxClients.Location = new System.Drawing.Point(270, 16);
            this.numMaxClients.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxClients.Name = "numMaxClients";
            this.numMaxClients.Size = new System.Drawing.Size(50, 20);
            this.numMaxClients.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblMaxRequests
            // 
            this.lblMaxRequests.AutoSize = true;
            this.lblMaxRequests.Location = new System.Drawing.Point(335, 18);
            this.lblMaxRequests.Name = "lblMaxRequests";
            this.lblMaxRequests.Text = "Макс. запросов/клиент:";
            // 
            // numMaxRequests
            // 
            this.numMaxRequests.Location = new System.Drawing.Point(490, 16);
            this.numMaxRequests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxRequests.Name = "numMaxRequests";
            this.numMaxRequests.Size = new System.Drawing.Size(50, 20);
            this.numMaxRequests.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // colFrom / colTo / colRate / lstRates
            // 
            this.colFrom.Text = "Из";
            this.colTo.Text = "В";
            this.colRate.Text = "Курс";
            this.lstRates.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colFrom, this.colTo, this.colRate });
            this.lstRates.FullRowSelect = true;
            this.lstRates.GridLines = true;
            this.lstRates.HideSelection = false;
            this.lstRates.Location = new System.Drawing.Point(12, 50);
            this.lstRates.Name = "lstRates";
            this.lstRates.Size = new System.Drawing.Size(300, 200);
            this.lstRates.View = System.Windows.Forms.View.Details;
            // 
            // btnAddRate
            // 
            this.btnAddRate.Location = new System.Drawing.Point(12, 256);
            this.btnAddRate.Name = "btnAddRate";
            this.btnAddRate.Size = new System.Drawing.Size(300, 28);
            this.btnAddRate.Text = "Добавить пару валют";
            this.btnAddRate.UseVisualStyleBackColor = true;
            this.btnAddRate.Click += new System.EventHandler(this.btnAddRate_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(320, 50);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(440, 200);
            // 
            // lstSessions
            // 
            this.lstSessions.FormattingEnabled = true;
            this.lstSessions.Location = new System.Drawing.Point(320, 256);
            this.lstSessions.Name = "lstSessions";
            this.lstSessions.Size = new System.Drawing.Size(440, 120);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(772, 386);
            this.Controls.Add(this.lstSessions);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnAddRate);
            this.Controls.Add(this.lstRates);
            this.Controls.Add(this.numMaxRequests);
            this.Controls.Add(this.lblMaxRequests);
            this.Controls.Add(this.numMaxClients);
            this.Controls.Add(this.lblMaxClients);
            this.Controls.Add(this.btnStart);
            this.Name = "Form1";
            this.Text = "Сервер курсов валют";
            ((System.ComponentModel.ISupportInitialize)(this.numMaxClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxRequests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.NumericUpDown numMaxClients;
        private System.Windows.Forms.Label lblMaxClients;
        private System.Windows.Forms.NumericUpDown numMaxRequests;
        private System.Windows.Forms.Label lblMaxRequests;
        private System.Windows.Forms.ListView lstRates;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.ColumnHeader colTo;
        private System.Windows.Forms.ColumnHeader colRate;
        private System.Windows.Forms.Button btnAddRate;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.ListBox lstSessions;
    }
}