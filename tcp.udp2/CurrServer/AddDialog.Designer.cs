namespace CurrServer
{
    partial class AddDialog
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpRate = new System.Windows.Forms.GroupBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblVal = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.btnOkRate = new System.Windows.Forms.Button();
            this.grpUser = new System.Windows.Forms.GroupBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnOkUser = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpRate.SuspendLayout();
            this.grpUser.SuspendLayout();
            this.SuspendLayout();
            // grpRate
            this.grpRate.Controls.Add(this.lblFrom);
            this.grpRate.Controls.Add(this.lblTo);
            this.grpRate.Controls.Add(this.lblVal);
            this.grpRate.Controls.Add(this.txtFrom);
            this.grpRate.Controls.Add(this.txtTo);
            this.grpRate.Controls.Add(this.txtValue);
            this.grpRate.Controls.Add(this.btnOkRate);
            this.grpRate.Location = new System.Drawing.Point(12, 12);
            this.grpRate.Name = "grpRate";
            this.grpRate.Size = new System.Drawing.Size(300, 140);
            this.grpRate.TabStop = false;
            this.grpRate.Text = "Добавить курс";
            // lblFrom/lblTo/lblVal
            this.lblFrom.AutoSize = true; this.lblFrom.Location = new System.Drawing.Point(10, 25); this.lblFrom.Text = "Из:";
            this.lblTo.AutoSize = true; this.lblTo.Location = new System.Drawing.Point(10, 55); this.lblTo.Text = "В:";
            this.lblVal.AutoSize = true; this.lblVal.Location = new System.Drawing.Point(10, 85); this.lblVal.Text = "Курс:";
            // TextBoxes
            this.txtFrom.Location = new System.Drawing.Point(70, 22); this.txtFrom.Size = new System.Drawing.Size(100, 20); this.txtFrom.Text = "USD";
            this.txtTo.Location = new System.Drawing.Point(70, 52); this.txtTo.Size = new System.Drawing.Size(100, 20); this.txtTo.Text = "EUR";
            this.txtValue.Location = new System.Drawing.Point(70, 82); this.txtValue.Size = new System.Drawing.Size(100, 20); this.txtValue.Text = "0.92";
            // btnOkRate
            this.btnOkRate.Location = new System.Drawing.Point(10, 110); this.btnOkRate.Size = new System.Drawing.Size(280, 25); this.btnOkRate.Text = "Добавить курс";
            this.btnOkRate.Click += new System.EventHandler(this.btnOkRate_Click);
            // grpUser
            this.grpUser.Controls.Add(this.lblLogin);
            this.grpUser.Controls.Add(this.lblPass);
            this.grpUser.Controls.Add(this.txtLogin);
            this.grpUser.Controls.Add(this.txtPass);
            this.grpUser.Controls.Add(this.btnOkUser);
            this.grpUser.Location = new System.Drawing.Point(325, 12);
            this.grpUser.Name = "grpUser";
            this.grpUser.Size = new System.Drawing.Size(300, 140);
            this.grpUser.TabStop = false;
            this.grpUser.Text = "Добавить пользователя";
            // lblLogin/lblPass
            this.lblLogin.AutoSize = true; this.lblLogin.Location = new System.Drawing.Point(10, 25); this.lblLogin.Text = "Логин:";
            this.lblPass.AutoSize = true; this.lblPass.Location = new System.Drawing.Point(10, 55); this.lblPass.Text = "Пароль:";
            // TextBoxes
            this.txtLogin.Location = new System.Drawing.Point(70, 22); this.txtLogin.Size = new System.Drawing.Size(200, 20);
            this.txtPass.Location = new System.Drawing.Point(70, 52); this.txtPass.Size = new System.Drawing.Size(200, 20);
            // btnOkUser
            this.btnOkUser.Location = new System.Drawing.Point(10, 110); this.btnOkUser.Size = new System.Drawing.Size(280, 25); this.btnOkUser.Text = "Добавить пользователя";
            this.btnOkUser.Click += new System.EventHandler(this.btnOkUser_Click);
            // btnClose
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.Location = new System.Drawing.Point(325, 160);
            this.btnClose.Size = new System.Drawing.Size(300, 30);
            this.btnClose.Text = "Закрыть";
            // AddDialog
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(637, 202);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpUser);
            this.Controls.Add(this.grpRate);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление данными";
            this.grpRate.ResumeLayout(false); this.grpRate.PerformLayout();
            this.grpUser.ResumeLayout(false); this.grpUser.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpRate;
        private System.Windows.Forms.Label lblFrom, lblTo, lblVal;
        private System.Windows.Forms.TextBox txtFrom, txtTo, txtValue;
        private System.Windows.Forms.Button btnOkRate;
        private System.Windows.Forms.GroupBox grpUser;
        private System.Windows.Forms.Label lblLogin, lblPass;
        private System.Windows.Forms.TextBox txtLogin, txtPass;
        private System.Windows.Forms.Button btnOkUser;
        private System.Windows.Forms.Button btnClose;
    }
}