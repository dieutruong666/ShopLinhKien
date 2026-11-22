using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormKho : Form
    {
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        OracleConnection con;

        public FormKho()
        {
            InitializeComponent();
        }

        private void LoadKho()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM Kho";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView2.AutoGenerateColumns = false;
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["colMakho"].DataPropertyName = "MaKho";
                dataGridView2.Columns["colTenkho"].DataPropertyName = "TenKho";
                dataGridView2.Columns["colDiachi"].DataPropertyName = "DiaChi";
                dataGridView2.ReadOnly = true;
                dataGridView2.AllowUserToAddRows = false;
                dataGridView2.AllowUserToDeleteRows = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaKho.Clear();
            txtTenKho.Clear();
            txtDiachi.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKho.Text) || string.IsNullOrWhiteSpace(txtTenKho.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                string checkSql = "SELECT COUNT(*) FROM Kho WHERE MaKho = :MaKho";
                OracleCommand checkCmd = new OracleCommand(checkSql, con);
                checkCmd.Parameters.Add(":MaKho", txtMaKho.Text);
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    MessageBox.Show("Mã kho đã tồn tại!");
                    return;
                }

                string sql = "INSERT INTO Kho(MaKho, TenKho, DiaChi) VALUES (:MaKho, :TenKho, :DiaChi)";
                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add(":MaKho", txtMaKho.Text);
                cmd.Parameters.Add(":TenKho", txtTenKho.Text);
                cmd.Parameters.Add(":DiaChi", txtDiachi.Text);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm thành công.");
                    btnReset.PerformClick();
                    LoadKho();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKho.Text))
            {
                MessageBox.Show("Chọn kho cần sửa.");
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "UPDATE Kho SET TenKho = :TenKho, DiaChi = :DiaChi WHERE MaKho = :MaKho";
                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add(":MaKho", txtMaKho.Text);
                cmd.Parameters.Add(":TenKho", txtTenKho.Text);
                cmd.Parameters.Add(":DiaChi", txtDiachi.Text);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Sửa thành công.");
                        LoadKho();
                        btnReset.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy kho cần sửa.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKho.Text))
            {
                MessageBox.Show("Chọn kho cần xóa.");
                return;
            }

            if (MessageBox.Show("Xóa kho này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "DELETE FROM Kho WHERE MaKho = :MaKho";
                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add(":MaKho", txtMaKho.Text);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Xóa thành công.");
                        LoadKho();
                        btnReset.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy kho cần xóa.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa. Lý do: " + ex.Message);
                }
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
                txtMaKho.Text = row.Cells["colMakho"].Value.ToString();
                txtTenKho.Text = row.Cells["colTenkho"].Value.ToString();
                txtDiachi.Text = row.Cells["colDiachi"].Value.ToString();
            }
        }

        private void FormKho_Load(object sender, EventArgs e)
        {
            LoadKho();
        }
    }
}
