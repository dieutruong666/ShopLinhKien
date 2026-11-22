using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ShopBanHangDienTu
{
    public partial class OTPForm : Form
    {
        private readonly string _email;
        private readonly string _password;
        private readonly ApiService _api;
        private int countdown = 60;

        public OTPForm(string email, string password, ApiService api)
        {
            InitializeComponent();
            _email = email;
            _password = password;
            _api = api;
            lblEmail.Text = $"OTP đã gửi đến: {_email}";
            SetupOtpInputs();
            timerResend.Start();
        }

        private void SetupOtpInputs()
        {
            foreach (TextBox t in new[] { txtOtp1, txtOtp2, txtOtp3, txtOtp4, txtOtp5, txtOtp6 })
            {
                t.MaxLength = 1;
                t.TextAlign = HorizontalAlignment.Center;
                t.Font = new Font("Segoe UI", 22, FontStyle.Bold);
                t.TextChanged += (s, e) =>
                {
                    if (t.Text.Length == 1)
                        this.SelectNextControl(t, true, true, true, true);
                };
            }
        }

        private async void btnVerify_Click(object sender, EventArgs e)
        {
            string otp = txtOtp1.Text + txtOtp2.Text + txtOtp3.Text +
                         txtOtp4.Text + txtOtp5.Text + txtOtp6.Text;
            if (otp.Length != 6)
            {
                lblError.Text = "Vui lòng nhập đủ 6 số!";
                return;
            }

            var token = await _api.VerifyOtpAsync(_email, otp);
            if (token != null)
            {
                new FormMain(token, _email, _api).Show();
                this.Close();
            }
            else lblError.Text = "OTP sai hoặc hết hạn!";
        }

        private void timerResend_Tick(object sender, EventArgs e)
        {
            countdown--;
            lblResend.Text = $"Gửi lại sau: {countdown}s";
            if (countdown <= 0)
            {
                timerResend.Stop();
                lblResend.Text = "Ấn để gửi lại mã OTP";
                lblResend.ForeColor = Color.Blue;
            }
        }
        private async void label2_Click(object sender, EventArgs e)
        {
            if (!timerResend.Enabled)
            {
                await _api.RequestOtpAsync(_email, _password);
                countdown = 60;
                timerResend.Start();
                lblError.Text = "OTP đã gửi lại!";
                lblResend.ForeColor = Color.Black;
            }
        }
    }

}
