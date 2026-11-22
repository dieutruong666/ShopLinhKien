using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormSanPham : Form
    {
        private string _hinhAnh = "";
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        OracleConnection con;

        public FormSanPham()
        {
            InitializeComponent();
        }

        private void FormSanPham_Load(object sender, EventArgs e)
        {
            LoadLoai();
            LoadNhacc();
            LoadKho();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            LoadData();
        }

        private void LoadLoai()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM LoaiSanPham";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "TenLoai";
                comboBox1.ValueMember = "MaLoai";
            }
        }

        private void LoadNhacc()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT MaNCC, TenNCC FROM NhaCungCap";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox2.DataSource = dt;
                comboBox2.DisplayMember = "TenNCC";
                comboBox2.ValueMember = "MaNCC";
            }
        }

        private void LoadKho()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT MaKho, TenKho FROM Kho";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox3.DataSource = dt;
                comboBox3.DisplayMember = "TenKho";
                comboBox3.ValueMember = "MaKho";
            }
        }

        private void LoadBaoHanh(int masp)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "SELECT ThoiHan FROM BaoHanh WHERE MaSP = :masp";
                using (OracleCommand cmd = new OracleCommand(sql, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Int32).Value = masp;
                    object kq = cmd.ExecuteScalar();

                    numericUpDown1.Value = (kq != null && kq != DBNull.Value) ? Convert.ToDecimal(kq) : 0;
                }
            }
        }

        private void LoadData()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM SanPham";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["colMasp"].DataPropertyName = "MaSP";
                dataGridView1.Columns["colTensp"].DataPropertyName = "TenSP";
                dataGridView1.Columns["colMaloai"].DataPropertyName = "MaLoai";
                dataGridView1.Columns["colNhacc"].DataPropertyName = "MaNCC";
                dataGridView1.Columns["colMakho"].DataPropertyName = "MaKho";
                dataGridView1.Columns["colDongia"].DataPropertyName = "DonGia";
                dataGridView1.Columns["colSL"].DataPropertyName = "SoLuong";
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Bạn phải chọn sản phẩm để sửa!");
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                string sql = @"UPDATE SanPham SET 
                               TenSP = :tensp,
                               MaLoai = :maloai,
                               MaNCC = :mancc,
                               MaKho = :makho,
                               DonGia = :dongia,
                               SoLuong = :soluong,
                               MoTa = :mota,
                               HinhAnh = :hinh
                               WHERE MaSP = :masp";

                using (OracleCommand cmd = new OracleCommand(sql, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmd.Parameters.Add("tensp", OracleDbType.Varchar2).Value = textBox2.Text;
                    cmd.Parameters.Add("maloai", OracleDbType.Varchar2).Value = comboBox1.SelectedValue;
                    cmd.Parameters.Add("mancc", OracleDbType.Varchar2).Value = comboBox2.SelectedValue;
                    cmd.Parameters.Add("makho", OracleDbType.Varchar2).Value = comboBox3.SelectedValue;
                    cmd.Parameters.Add("dongia", OracleDbType.Decimal).Value = decimal.Parse(textBox3.Text);
                    cmd.Parameters.Add("soluong", OracleDbType.Int32).Value = int.Parse(textBox4.Text);
                    cmd.Parameters.Add("mota", OracleDbType.Varchar2).Value = textBox5.Text;
                    cmd.Parameters.Add("hinh", OracleDbType.Varchar2).Value = _hinhAnh;
                    cmd.ExecuteNonQuery();
                }

                string sqlBH = @"UPDATE BaoHanh SET ThoiHan = :thoihan WHERE MaSP = :masp";
                using (OracleCommand cmdBH = new OracleCommand(sqlBH, con))
                {
                    cmdBH.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmdBH.Parameters.Add("thoihan", OracleDbType.Decimal).Value = numericUpDown1.Value;
                    cmdBH.ExecuteNonQuery();
                }

                con.Close();
            }

            MessageBox.Show("Sửa thông tin thành công!");
            LoadData();
        }

        private void LoadMota(int masp)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT MoTa FROM SanPham WHERE MaSP = :masp";
                using (OracleCommand cmd = new OracleCommand(cl, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Int32).Value = masp;
                    object kq = cmd.ExecuteScalar();
                    textBox5.Text = (kq != null && kq != DBNull.Value) ? kq.ToString() : "";
                }
            }
        }

        private void LoadAnh(int masp)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "SELECT HinhAnh FROM SanPham WHERE MaSP = :masp";
                using (OracleCommand cmd = new OracleCommand(sql, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Int32).Value = masp;
                    object kq = cmd.ExecuteScalar();

                    if (pictureBox2.Image != null)
                    {
                        pictureBox2.Image.Dispose();
                        pictureBox2.Image = null;
                    }

                    if (kq != null && kq != DBNull.Value)
                    {
                        string fullPath = Path.Combine(Application.StartupPath, kq.ToString());
                        if (File.Exists(fullPath))
                            pictureBox2.Image = Image.FromFile(fullPath);
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            comboBox1.SelectedValue = row.Cells["colMaloai"].Value.ToString();
            textBox1.Text = row.Cells["colMasp"].Value.ToString();
            textBox2.Text = row.Cells["colTensp"].Value.ToString();
            comboBox2.SelectedValue = row.Cells["colNhacc"].Value.ToString();
            comboBox3.SelectedValue = row.Cells["colMakho"].Value.ToString();
            textBox3.Text = row.Cells["colDongia"].Value.ToString();
            textBox4.Text = row.Cells["colSL"].Value.ToString();

            int masp = Convert.ToInt32(row.Cells["colMasp"].Value);
            LoadBaoHanh(masp);
            LoadMota(masp);
            LoadAnh(masp);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            numericUpDown1.Value = 0;
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1
                || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Bạn cần nhập đầy đủ thông tin!");
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out decimal dongia) || !int.TryParse(textBox4.Text, out int soluong))
            {
                MessageBox.Show("Đơn giá hoặc số lượng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string check = "SELECT COUNT(*) FROM SanPham WHERE MaSP = :masp";
                using (OracleCommand cmdCheck = new OracleCommand(check, con))
                {
                    cmdCheck.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    int exists = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (exists > 0)
                    {
                        MessageBox.Show("Mã sản phẩm đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string sql = @"INSERT INTO SanPham(MaSP, TenSP, MaLoai, MaNCC, MaKho, DonGia, SoLuong, MoTa, HinhAnh)
                               VALUES (:masp, :tensp, :maloai, :mancc, :makho, :dongia, :soluong, :mota, :hinh)";

                using (OracleCommand cmd = new OracleCommand(sql, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmd.Parameters.Add("tensp", OracleDbType.Varchar2).Value = textBox2.Text;
                    cmd.Parameters.Add("maloai", OracleDbType.Varchar2).Value = comboBox1.SelectedValue;
                    cmd.Parameters.Add("mancc", OracleDbType.Varchar2).Value = comboBox2.SelectedValue;
                    cmd.Parameters.Add("makho", OracleDbType.Varchar2).Value = comboBox3.SelectedValue;
                    cmd.Parameters.Add("dongia", OracleDbType.Decimal).Value = dongia;
                    cmd.Parameters.Add("soluong", OracleDbType.Int32).Value = soluong;
                    cmd.Parameters.Add("mota", OracleDbType.Varchar2).Value = textBox5.Text;
                    cmd.Parameters.Add("hinh", OracleDbType.Varchar2).Value = _hinhAnh;
                    cmd.ExecuteNonQuery();
                }

                string cl = @"INSERT INTO BaoHanh(MaSP, ThoiHan) VALUES (:masp, :thoihan)";
                using (OracleCommand cmd = new OracleCommand(cl, con))
                {
                    cmd.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmd.Parameters.Add("thoihan", OracleDbType.Decimal).Value = numericUpDown1.Value;
                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }

            MessageBox.Show("Thêm sản phẩm thành công.");
            LoadData();
            btnReset.PerformClick();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Bạn phải chọn sản phẩm để xóa.");
                return;
            }

            DialogResult r = MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);
            if (r == DialogResult.No) return;

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                string sqlBH = "DELETE FROM BaoHanh WHERE MaSP = :masp";
                using (OracleCommand cmdBH = new OracleCommand(sqlBH, con))
                {
                    cmdBH.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmdBH.ExecuteNonQuery();
                }

                string sqlSP = "DELETE FROM SanPham WHERE MaSP = :masp";
                using (OracleCommand cmdSP = new OracleCommand(sqlSP, con))
                {
                    cmdSP.Parameters.Add("masp", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmdSP.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Xóa thành công.");
            LoadData();
            btnReset.PerformClick();
        }

        private void btnAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh sản phẩm";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (pictureBox2.Image != null)
                    {
                        pictureBox2.Image.Dispose();
                        pictureBox2.Image = null;
                    }

                    pictureBox2.Image = Image.FromFile(ofd.FileName);

                    string fileName = Path.GetFileName(ofd.FileName);
                    string destFolder = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(destFolder))
                        Directory.CreateDirectory(destFolder);

                    string destPath = Path.Combine(destFolder, fileName);
                    File.Copy(ofd.FileName, destPath, true);

                    _hinhAnh = Path.Combine("Images", fileName);
                }
            }
        }
    }
}
