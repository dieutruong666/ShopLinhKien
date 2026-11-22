using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormNhaCungCap : Form
    {
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        OracleConnection con;

        public FormNhaCungCap()
        {
            InitializeComponent();
        }

        public void Loadcbo()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM LoaiSanPham";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboLoai.DataSource = dt;
                cboLoai.DisplayMember = "TenLoai";
                cboLoai.ValueMember = "MaLoai";
            }
        }

        private void FormNhaCungCap_Load(object sender, EventArgs e)
        {
            Loadcbo();
            cboLoai.SelectedIndex = -1;
            LoadData();
        }

        private void LoadData()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM NhaCungCap";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView2.AutoGenerateColumns = false;
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["colMancc"].DataPropertyName = "MaNCC";
                dataGridView2.Columns["colTenncc"].DataPropertyName = "TenNCC";
                dataGridView2.Columns["colDiachi"].DataPropertyName = "DiaChi";
                dataGridView2.Columns["colSDT"].DataPropertyName = "SDT";
                dataGridView2.Columns["colEmail"].DataPropertyName = "Email";
                dataGridView2.ReadOnly = true;
                dataGridView2.AllowUserToAddRows = false;
                dataGridView2.AllowUserToDeleteRows = false;
            }
        }

        private void LoadNcctheoLoai(int maloai)
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = @"
                    SELECT DISTINCT n.MaNCC, n.TenNCC, n.DiaChi, n.SDT, n.Email
                    FROM NhaCungCap n
                    JOIN SanPham sp ON n.MaNCC = sp.MaNCC
                    WHERE sp.MaLoai = :maloai";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                da.SelectCommand.Parameters.Add("maloai", OracleDbType.Int32).Value = maloai;
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView2.AutoGenerateColumns = false;
                dataGridView2.DataSource = dt;
                dataGridView2.Columns["colMancc"].DataPropertyName = "MaNCC";
                dataGridView2.Columns["colTenncc"].DataPropertyName = "TenNCC";
                dataGridView2.Columns["colDiachi"].DataPropertyName = "DiaChi";
                dataGridView2.Columns["colSDT"].DataPropertyName = "SDT";
                dataGridView2.Columns["colEmail"].DataPropertyName = "Email";
                dataGridView2.ReadOnly = true;
                dataGridView2.AllowUserToAddRows = false;
                dataGridView2.AllowUserToDeleteRows = false;
            }
        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoai.SelectedValue == null || cboLoai.SelectedIndex == -1)
                return;

            if (int.TryParse(cboLoai.SelectedValue.ToString(), out int maloai))
                LoadNcctheoLoai(maloai);
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["colMancc"].Value.ToString();
                txtTenNCC.Text = row.Cells["colTenncc"].Value.ToString();
                txtDiachi.Text = row.Cells["colDiachi"].Value.ToString();
                txtSdt.Text = row.Cells["colSDT"].Value.ToString();
                txtEmail.Text = row.Cells["colEmail"].Value.ToString();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cboLoai.SelectedIndex = -1;
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtDiachi.Clear();
            txtSdt.Clear();
            txtEmail.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text) || string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string checkSql = "SELECT COUNT(*) FROM NhaCungCap WHERE MaNCC = :MaNCC";
                OracleCommand checkCmd = new OracleCommand(checkSql, con);
                checkCmd.Parameters.Add("MaNCC", OracleDbType.Varchar2).Value = txtMaNCC.Text;
                int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (exists > 0)
                {
                    MessageBox.Show("Mã nhà cung cấp đã tồn tại!");
                    return;
                }

                string sql = @"
                    INSERT INTO NhaCungCap(MaNCC, TenNCC, DiaChi, SDT, Email)
                    VALUES (:MaNCC, :TenNCC, :DiaChi, :SDT, :Email)";

                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add("MaNCC", OracleDbType.Varchar2).Value = txtMaNCC.Text;
                cmd.Parameters.Add("TenNCC", OracleDbType.Varchar2).Value = txtTenNCC.Text;
                cmd.Parameters.Add("DiaChi", OracleDbType.Varchar2).Value = txtDiachi.Text;
                cmd.Parameters.Add("SDT", OracleDbType.Varchar2).Value = txtSdt.Text;
                cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text;

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm thành công.");
                    btnReset.PerformClick();
                    LoadData();
                    if (cboLoai.SelectedIndex != -1)
                        LoadNcctheoLoai(int.Parse(cboLoai.SelectedValue.ToString()));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Chọn nhà cung cấp cần sửa.");
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = @"
                    UPDATE NhaCungCap 
                    SET TenNCC = :TenNCC, DiaChi = :DiaChi, SDT = :SDT, Email = :Email
                    WHERE MaNCC = :MaNCC";

                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add("MaNCC", OracleDbType.Varchar2).Value = txtMaNCC.Text;
                cmd.Parameters.Add("TenNCC", OracleDbType.Varchar2).Value = txtTenNCC.Text;
                cmd.Parameters.Add("DiaChi", OracleDbType.Varchar2).Value = txtDiachi.Text;
                cmd.Parameters.Add("SDT", OracleDbType.Varchar2).Value = txtSdt.Text;
                cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text;

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Sửa thành công.");
                    if (cboLoai.SelectedIndex != -1)
                        LoadNcctheoLoai(int.Parse(cboLoai.SelectedValue.ToString()));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Chọn nhà cung cấp cần xóa.");
                return;
            }

            if (MessageBox.Show("Xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "DELETE FROM NhaCungCap WHERE MaNCC = :MaNCC";
                OracleCommand cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add("MaNCC", OracleDbType.Varchar2).Value = txtMaNCC.Text;

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xóa thành công.");
                    if (cboLoai.SelectedIndex != -1)
                        LoadNcctheoLoai(int.Parse(cboLoai.SelectedValue.ToString()));
                    btnReset_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa. Lý do: " + ex.Message);
                }
            }
        }
    }
}
