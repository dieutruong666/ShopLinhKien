using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
//using Microsoft.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;

namespace ShopBanHangDienTu
{
    public partial class LoginForm : Form
    {
        private readonly ApiService _api;
        private string captchaCode = "";
        private int loginAttempts = 0;
        private DateTime lockoutUntil;
        public LoginForm(ApiService api)
        {
            InitializeComponent();
            _api = api;

            GenerateCaptcha();
        }
        private void GenerateCaptcha()
        {
            captchaCode = new Random().Next(10000, 99999).ToString();
            Bitmap bmp = new Bitmap(120, 40);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.DrawRectangle(Pens.Gray, 0, 0, bmp.Width - 1, bmp.Height - 1);
                g.DrawString(captchaCode, new Font("Arial", 18, FontStyle.Bold), Brushes.DarkBlue, 5, 5);
            }
            pictCaptcha.Image = bmp;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (DateTime.Now < lockoutUntil)
            {
                lblError.Text = "Bạn bị khóa tạm thời.";
                return;
            }

            if (txtCaptcha.Text != captchaCode)
            {
                lblError.Text = "Sai CAPTCHA!";
                GenerateCaptcha();
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (email == "" || password == "")
            {
                lblError.Text = "Vui lòng nhập đủ Email & Mật khẩu!";
                return;
            }

            var result = await _api.RequestOtpAsync(email, password);
            if (result == "OTP_SENT")
            {
                new OTPForm(email, password, _api).Show();
                this.Hide();
            }
            else
            {
                loginAttempts++;
                if (loginAttempts >= 5)
                {
                    lockoutUntil = DateTime.Now.AddMinutes(15);
                    lblError.Text = "Sai 5 lần! Hệ thống khóa 15 phút.";
                }
                else lblError.Text = $"Thông tin sai. Lần {loginAttempts}/5";
                GenerateCaptcha();
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new RegisterForm(_api).Show();
            this.Hide();
        }

        private void btnRecaptcha_Click(object sender, EventArgs e)
        {
            GenerateCaptcha();
        }
    }
}
