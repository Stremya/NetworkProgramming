using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace CurrServer
{
    public partial class AddDialog : Form
    {
        private Dictionary<(string, string), double> _rates;
        private Dictionary<string, string> _users;

        public AddDialog(Dictionary<(string, string), double> rates, Dictionary<string, string> users)
        {
            InitializeComponent();
            _rates = rates;
            _users = users;
        }

        private void btnOkRate_Click(object sender, EventArgs e)
        {
            string from = txtFrom.Text.Trim().ToUpper();
            string to = txtTo.Text.Trim().ToUpper();
            if (double.TryParse(txtValue.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
            {
                _rates[(from, to)] = val;
                MessageBox.Show($"Курс {from}->{to} = {val} сохранён.");
            }
            else MessageBox.Show("Некорректное значение курса.");
        }

        private void btnOkUser_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPass.Text.Trim();
            if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(pass))
            {
                _users[login] = pass;
                MessageBox.Show($"Пользователь {login} добавлен.");
            }
            else MessageBox.Show("Логин и пароль обязательны.");
        }
    }
}