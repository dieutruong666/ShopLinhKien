using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormHoaDon : Form
    {
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        private OracleConnection con;

        public FormHoaDon()
        {
            InitializeComponent();
        }

        private void LoadKH(int mahd)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = @"SELECT HoTen 
                              FROM KhachHang kh
                              JOIN HoaDon hd ON kh.MaKH = hd.MaKH
                              WHERE MaHD = :mahd";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                da.SelectCommand.Parameters.Add("mahd", OracleDbType.Int32).Value = mahd;
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    txtTenKH.Text = dt.Rows[0]["HoTen"].ToString();
            }
        }

        private void LoadNV(int mahd)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = @"SELECT HoTen 
                              FROM NhanVien nv
                              JOIN HoaDon hd ON nv.MaNV = hd.MaNV
                              WHERE MaHD = :mahd";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                da.SelectCommand.Parameters.Add("mahd", OracleDbType.Int32).Value = mahd;
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    textBox4.Text = dt.Rows[0]["HoTen"].ToString();
            }
        }

        private void LoadData()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM HoaDon";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["colMaHD"].DataPropertyName = "MaHD";
                dataGridView1.Columns["colNgaylap"].DataPropertyName = "NgayLap";
                dataGridView1.Columns["colTongtien"].DataPropertyName = "TongTien";
                dataGridView1.Columns["colTenngnhan"].DataPropertyName = "TenNguoiNhan";
                dataGridView1.Columns["colDchigh"].DataPropertyName = "DiaChiGiaoHang";
                dataGridView1.Columns["colSDT"].DataPropertyName = "SoDienThoai";
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
        }

        private void LoadGhichu(int mahd)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT Ghichu FROM HoaDon WHERE MaHD = :mahd";
                using (OracleCommand cmd = new OracleCommand(cl, con))
                {
                    cmd.Parameters.Add("mahd", OracleDbType.Int32).Value = mahd;
                    object kq = cmd.ExecuteScalar();
                    textBox5.Text = kq != null && kq != DBNull.Value ? kq.ToString() : "";
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMahd.Clear();
            txtTenKH.Clear();
            textBox4.Clear();
            textBox1.Clear();
            textBox3.Clear();
            txtSDT.Clear();
            txtTongtien.Clear();
            textBox5.Clear();
            dateTimePicker3.Value = DateTime.Today;
        }

        private void btnXemchitiet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahd.Text))
            {
                MessageBox.Show("Chọn hóa đơn muốn xem chi tiết!");
                return;
            }
            int mahd = int.Parse(txtMahd.Text);
            FormChiTiet fct = new FormChiTiet(mahd);
            fct.ShowDialog();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahd.Text) ||
                string.IsNullOrWhiteSpace(txtTenKH.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Bạn cần nhập đầy đủ thông tin!");
                return;
            }

            if (!decimal.TryParse(txtTongtien.Text, out decimal tongtien))
            {
                MessageBox.Show("Tổng tiền không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                // Lấy MaKH
                string sqlMaKH = "SELECT MaKH FROM KhachHang WHERE HoTen = :tenkh";
                OracleCommand cmdKH = new OracleCommand(sqlMaKH, con);
                cmdKH.Parameters.Add("tenkh", OracleDbType.Varchar2).Value = txtTenKH.Text;
                object objMaKH = cmdKH.ExecuteScalar();
                if (objMaKH == null) { MessageBox.Show("Tên khách hàng không tồn tại!"); return; }
                int makh = Convert.ToInt32(objMaKH);

                // Lấy MaNV
                string sqlMaNV = "SELECT MaNV FROM NhanVien WHERE HoTen = :tennv";
                OracleCommand cmdNV = new OracleCommand(sqlMaNV, con);
                cmdNV.Parameters.Add("tennv", OracleDbType.Varchar2).Value = textBox4.Text;
                object objMaNV = cmdNV.ExecuteScalar();
                if (objMaNV == null) { MessageBox.Show("Tên nhân viên không tồn tại!"); return; }
                int manv = Convert.ToInt32(objMaNV);

                // Chèn hóa đơn
                string sqlInsert = @"INSERT INTO HoaDon(MaHD, MaKH, MaNV, NgayLap, TongTien, TenNguoiNhan, DiaChiGiaoHang, SoDienThoai, Ghichu)
                                     VALUES(:mahd, :makh, :manv, :ngaylap, :tongtien, :tennn, :diachi, :sdt, :ghichu)";
                using (OracleCommand cmd = new OracleCommand(sqlInsert, con))
                {
                    cmd.Parameters.Add("mahd", OracleDbType.Int32).Value = txtMahd.Text;
                    cmd.Parameters.Add("makh", OracleDbType.Int32).Value = makh;
                    cmd.Parameters.Add("manv", OracleDbType.Int32).Value = manv;
                    cmd.Parameters.Add("ngaylap", OracleDbType.Date).Value = dateTimePicker3.Value.Date;
                    cmd.Parameters.Add("tongtien", OracleDbType.Decimal).Value = tongtien;
                    cmd.Parameters.Add("tennn", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmd.Parameters.Add("diachi", OracleDbType.Varchar2).Value = textBox3.Text;
                    cmd.Parameters.Add("sdt", OracleDbType.Varchar2).Value = txtSDT.Text;
                    cmd.Parameters.Add("ghichu", OracleDbType.Varchar2).Value = textBox5.Text;
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm hóa đơn thành công!");
                LoadData();
                btnReset.PerformClick();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahd.Text) ||
                string.IsNullOrWhiteSpace(txtTenKH.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Bạn cần nhập đầy đủ thông tin!");
                return;
            }

            if (!decimal.TryParse(txtTongtien.Text, out decimal tongtien))
            {
                MessageBox.Show("Tổng tiền không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                // Lấy MaKH
                string sqlMaKH = "SELECT MaKH FROM KhachHang WHERE HoTen = :tenkh";
                OracleCommand cmdKH = new OracleCommand(sqlMaKH, con);
                cmdKH.Parameters.Add("tenkh", OracleDbType.Varchar2).Value = txtTenKH.Text;
                object objMaKH = cmdKH.ExecuteScalar();
                if (objMaKH == null) { MessageBox.Show("Tên khách hàng không tồn tại!"); return; }
                int makh = Convert.ToInt32(objMaKH);

                // Lấy MaNV
                string sqlMaNV = "SELECT MaNV FROM NhanVien WHERE HoTen = :tennv";
                OracleCommand cmdNV = new OracleCommand(sqlMaNV, con);
                cmdNV.Parameters.Add("tennv", OracleDbType.Varchar2).Value = textBox4.Text;
                object objMaNV = cmdNV.ExecuteScalar();
                if (objMaNV == null) { MessageBox.Show("Tên nhân viên không tồn tại!"); return; }
                int manv = Convert.ToInt32(objMaNV);

                // Cập nhật hóa đơn
                string sqlUpdate = @"UPDATE HoaDon 
                                     SET MaKH = :makh, MaNV = :manv, NgayLap = :ngaylap, TongTien = :tongtien,
                                         TenNguoiNhan = :tennn, DiaChiGiaoHang = :diachi, SoDienThoai = :sdt, Ghichu = :ghichu
                                     WHERE MaHD = :mahd";
                using (OracleCommand cmd = new OracleCommand(sqlUpdate, con))
                {
                    cmd.Parameters.Add("mahd", OracleDbType.Int32).Value = txtMahd.Text;
                    cmd.Parameters.Add("makh", OracleDbType.Int32).Value = makh;
                    cmd.Parameters.Add("manv", OracleDbType.Int32).Value = manv;
                    cmd.Parameters.Add("ngaylap", OracleDbType.Date).Value = dateTimePicker3.Value.Date;
                    cmd.Parameters.Add("tongtien", OracleDbType.Decimal).Value = tongtien;
                    cmd.Parameters.Add("tennn", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmd.Parameters.Add("diachi", OracleDbType.Varchar2).Value = textBox3.Text;
                    cmd.Parameters.Add("sdt", OracleDbType.Varchar2).Value = txtSDT.Text;
                    cmd.Parameters.Add("ghichu", OracleDbType.Varchar2).Value = textBox5.Text;
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật hóa đơn thành công!");
                LoadData();
                btnReset.PerformClick();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMahd.Text))
            {
                MessageBox.Show("Chọn hóa đơn cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                // Xóa chi tiết hóa đơn trước
                string delChiTiet = "DELETE FROM ChiTietHoaDon WHERE MaHD = :mahd";
                using (OracleCommand cmd = new OracleCommand(delChiTiet, con))
                {
                    cmd.Parameters.Add("mahd", OracleDbType.Int32).Value = txtMahd.Text;
                    cmd.ExecuteNonQuery();
                }

                // Xóa hóa đơn
                string delHoaDon = "DELETE FROM HoaDon WHERE MaHD = :mahd";
                using (OracleCommand cmd = new OracleCommand(delHoaDon, con))
                {
                    cmd.Parameters.Add("mahd", OracleDbType.Int32).Value = txtMahd.Text;
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa hóa đơn thành công!");
                LoadData();
                btnReset.PerformClick();
            }
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMahd.Text = row.Cells["colMaHD"].Value.ToString();

                if (row.Cells["colNgaylap"].Value != null && row.Cells["colNgaylap"].Value != DBNull.Value)
                {
                    dateTimePicker3.Value = Convert.ToDateTime(row.Cells["colNgaylap"].Value);
                }
                txtTongtien.Text = row.Cells["colTongtien"].Value.ToString();
                textBox1.Text = row.Cells["colTenngnhan"].Value.ToString();
                textBox3.Text = row.Cells["colDchigh"].Value.ToString();
                txtSDT.Text = row.Cells["colSDT"].Value.ToString();
                int mahd = Convert.ToInt32(row.Cells["colMaHD"].Value);
                LoadKH(mahd);
                LoadGhichu(mahd);
                LoadNV(mahd);
            }
        }
    }
}
