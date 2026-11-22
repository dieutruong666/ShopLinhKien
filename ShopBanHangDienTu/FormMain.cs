using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ShopBanHangDienTu
{
    public partial class FormMain : Form
    {
        private readonly ApiService _api;
        private readonly string _token;
        private readonly string _email;
        private Form currentForm = null;
        public FormMain(string token, string email, ApiService api)
        {
            InitializeComponent();
            _token = token;
            _email = email;
            _api = api;
        }
        private void SetupMenuLabels()
        {
            // Đặt PictureBox ở trên cùng
            pictureBox1.Dock = DockStyle.Top;


            // Tạo panel chứa menu label
            Panel menuPanel = new Panel();
            menuPanel.Dock = DockStyle.Fill;
            menuPanel.BackColor = Color.DimGray;
            panel1.Controls.Add(menuPanel);
            menuPanel.BringToFront();

            // Duyệt qua các Label có sẵn trong panel1, di chuyển sang menuPanel
            foreach (Control c in panel1.Controls.OfType<Label>().ToList())
            {
                panel1.Controls.Remove(c);
                menuPanel.Controls.Add(c);

                Label lbl = (Label)c;
                lbl.AutoSize = false;
                lbl.Dock = DockStyle.Top;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Padding = new Padding(12, 0, 12, 0);
                lbl.Height = 50;
                lbl.BackColor = Color.DimGray;
                lbl.ForeColor = Color.White;

                lbl.MouseEnter += LabelMenu_MouseEnter;
                lbl.MouseLeave += LabelMenu_MouseLeave;

            }
        }

        private void LabelMenu_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.BackColor = Color.FromArgb(80, 80, 80); // sáng hơn khi hover
            }
        }

        private void LabelMenu_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Label lbl)
            {
                lbl.BackColor = Color.DimGray; // trở lại màu cũ
            }
        }


        private void FormMain_Load(object sender, EventArgs e)
        {
            SetupMenuLabels();
        }


        private void OpenChildForm(Form child)
        {
            if (currentForm != null) currentForm.Close();
            currentForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            panel3.Controls.Clear();
            panel3.Controls.Add(child);
            child.Show();
        }


        private void label1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormSanPham());
        }

        private void label2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormNhaCungCap());
        }

        private void label3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormNhanVien());
        }

        private void label4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormKhachHang());
        }

        private void label5_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormKho());
        }

        private void label6_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormHoaDon());
        }

        private void label7_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThanhToan());
        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                new LoginForm(_api).Show();
                this.Close();
            }
        }
    }
}

