using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormChiTiet : Form
    {
        private int _mahd;
        private string _hinhAnh = "";
        private string _cnn_oracle = "User Id=sa;Password=sa;Data Source=localhost:1521/XE";
        private OracleConnection con;

        public FormChiTiet(int mahd)
        {
            InitializeComponent();
            _mahd = mahd;
        }

        private void LoadAnh(int masp)
        {
            using (OracleConnection con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "SELECT HinhAnh FROM SanPham WHERE MaSP = :masp";

                using (OracleCommand cmd = new OracleCommand(sql, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Int32).Value = masp;
                    object kq = cmd.ExecuteScalar();

                    if (kq == null || kq == DBNull.Value)
                    {
                        pictureBox2.Image = null;
                        return;
                    }

                    string relativePath = kq.ToString();
                    string fullPath = Path.Combine(Application.StartupPath, relativePath);

                    if (pictureBox2.Image != null)
                    {
                        pictureBox2.Image.Dispose();
                        pictureBox2.Image = null;
                    }

                    if (File.Exists(fullPath))
                    {
                        pictureBox2.Image = Image.FromFile(fullPath);
                    }
                    else
                    {
                        pictureBox2.Image = null;
                    }
                }
            }
        }

        private void LoadChitiet()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = @"SELECT ct.MaHD, sp.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia, sp.HinhAnh 
                               FROM ChiTietHoaDon ct
                               JOIN SanPham sp ON ct.MaSP = sp.MaSP
                               WHERE ct.MaHD = :mahd";

                OracleDataAdapter da = new OracleDataAdapter(sql, con);
                da.SelectCommand.Parameters.Add("mahd", OracleDbType.Int32).Value = _mahd;

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Gán dữ liệu vào TextBox
                    textBox1.Text = dt.Rows[0]["MaHD"].ToString();
                    textBox2.Text = dt.Rows[0]["TenSP"].ToString();
                    textBox4.Text = dt.Rows[0]["DonGia"].ToString();
                    textBox3.Text = dt.Rows[0]["SoLuong"].ToString();

                    int masp = Convert.ToInt32(dt.Rows[0]["MaSP"]);
                    LoadAnh(masp);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormChiTiet_Load(object sender, EventArgs e)
        {
            LoadChitiet();
        }
    }
}
