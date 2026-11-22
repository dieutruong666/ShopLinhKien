using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormKhachHang : Form
    {
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        OracleConnection con;

        public FormKhachHang()
        {
            InitializeComponent();
        }

        private void Loadkh()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM KhachHang";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["colMakh"].DataPropertyName = "MaKH";
                dataGridView1.Columns["colHoten"].DataPropertyName = "HoTen";
                dataGridView1.Columns["colNgaysinh"].DataPropertyName = "NgaySinh";
                dataGridView1.Columns["colSDT"].DataPropertyName = "SDT";
                dataGridView1.Columns["colEmail"].DataPropertyName = "Email";
                dataGridView1.Columns["colDchi"].DataPropertyName = "DiaChi";
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            Loadkh();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow data = dataGridView1.Rows[e.RowIndex];
                txtMakh.Text = data.Cells["colMakh"].Value.ToString();
                txtHoten.Text = data.Cells["colHoten"].Value.ToString();
                txtSDT.Text = data.Cells["colSDT"].Value.ToString();
                txtEmail.Text = data.Cells["colEmail"].Value.ToString();
                txtDchi.Text = data.Cells["colDchi"].Value.ToString();

                if (data.Cells["colNgaysinh"].Value != null && data.Cells["colNgaysinh"].Value != DBNull.Value)
                    dtBirth.Value = Convert.ToDateTime(data.Cells["colNgaysinh"].Value);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMakh.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                string checkSql = "SELECT COUNT(*) FROM KhachHang WHERE MaKH = :MaKH";
                OracleCommand checkCmd = new OracleCommand(checkSql, con);
                checkCmd.Parameters.Add(":MaKH", txtMakh.Text);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (exists > 0)
                {
                    MessageBox.Show("Mã khách hàng đã tồn tại!");
                    return;
                }

                string query = @"INSERT INTO KhachHang(MaKH, HoTen, NgaySinh, SDT, Email, DiaChi)
                                 VALUES (:MaKH, :HoTen, :NgaySinh, :SDT, :Email, :DiaChi)";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":MaKH", txtMakh.Text);
                cmd.Parameters.Add(":HoTen", txtHoten.Text);
                cmd.Parameters.Add(":NgaySinh", dtBirth.Value.Date);
                cmd.Parameters.Add(":SDT", txtSDT.Text);
                cmd.Parameters.Add(":Email", txtEmail.Text);
                cmd.Parameters.Add(":DiaChi", txtDchi.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm khách hàng thành công!");
                    Loadkh();
                    btnReset.PerformClick();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMakh.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = @"UPDATE KhachHang SET HoTen = :HoTen, NgaySinh = :NgaySinh, SDT = :SDT, Email = :Email, DiaChi = :DiaChi 
                                 WHERE MaKH = :MaKH";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":MaKH", txtMakh.Text);
                cmd.Parameters.Add(":HoTen", txtHoten.Text);
                cmd.Parameters.Add(":NgaySinh", dtBirth.Value.Date);
                cmd.Parameters.Add(":SDT", txtSDT.Text);
                cmd.Parameters.Add(":Email", txtEmail.Text);
                cmd.Parameters.Add(":DiaChi", txtDchi.Text);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Sửa thông tin thành công!");
                        Loadkh();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy khách hàng cần sửa!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa khách hàng: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMakh.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = "DELETE FROM KhachHang WHERE MaKH = :MaKH";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":MaKH", txtMakh.Text);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!");
                        Loadkh();
                        btnReset.PerformClick();
                    }
                    else
                        MessageBox.Show("Không tìm thấy khách hàng cần xóa!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMakh.Clear();
            txtHoten.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDchi.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtsearch.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại khách hàng cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = "SELECT * FROM KhachHang WHERE SDT = :SDT";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":SDT", txtsearch.Text);

                DataTable dt = new DataTable();
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Tìm thấy khách hàng!");
                    dataGridView1.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng!");
                }
            }
        }
    }
}
