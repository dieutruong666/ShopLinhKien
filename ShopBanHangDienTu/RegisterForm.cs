using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ShopBanHangDienTu
{
    public partial class RegisterForm : Form
    {
        private readonly ApiService _api;

        public RegisterForm(ApiService api)
        {
            InitializeComponent();
            _api = api;
        }
        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (email == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đủ Email & Mật khẩu!");
                return;
            }

            var res = await _api.RegisterAsync(email, password);
            if (res == "OK")
            {
                MessageBox.Show("Đăng ký thành công!");
                new OTPForm(email, password, _api).Show();
                this.Hide();
            }
            else MessageBox.Show("Email đã tồn tại!");
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new LoginForm(_api).Show();
            this.Hide();
        }
    }
}
