using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormNhanVien : Form
    {
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        OracleConnection con;

        public FormNhanVien()
        {
            InitializeComponent();
        }

        private void Loaddsnv()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM NhanVien";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["colManv"].DataPropertyName = "MaNV";
                dataGridView1.Columns["colHoten"].DataPropertyName = "HoTen";
                dataGridView1.Columns["colCV"].DataPropertyName = "ChucVu";
                dataGridView1.Columns["colSDT"].DataPropertyName = "SDT";
                dataGridView1.Columns["colEmail"].DataPropertyName = "Email";
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtManv.Clear();
            txtHoten.Clear();
            txtCV.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            Loaddsnv();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow data = dataGridView1.Rows[e.RowIndex];
                txtManv.Text = data.Cells["colManv"].Value.ToString();
                txtHoten.Text = data.Cells["colHoten"].Value.ToString();
                txtCV.Text = data.Cells["colCV"].Value.ToString();
                txtSDT.Text = data.Cells["colSDT"].Value.ToString();
                txtEmail.Text = data.Cells["colEmail"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtManv.Text) || string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = "INSERT INTO NhanVien (MaNV, HoTen, ChucVu, SDT, Email) VALUES (:MaNV, :HoTen, :ChucVu, :SDT, :Email)";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add("MaNV", OracleDbType.Varchar2).Value = txtManv.Text;
                    cmd.Parameters.Add("HoTen", OracleDbType.Varchar2).Value = txtHoten.Text;
                    cmd.Parameters.Add("ChucVu", OracleDbType.Varchar2).Value = txtCV.Text;
                    cmd.Parameters.Add("SDT", OracleDbType.Varchar2).Value = txtSDT.Text;
                    cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text;

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Loaddsnv();
                        btnReset.PerformClick();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message);
                    }
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtManv.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = "UPDATE NhanVien SET HoTen = :HoTen, ChucVu = :ChucVu, SDT = :SDT, Email = :Email WHERE MaNV = :MaNV";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add("MaNV", OracleDbType.Varchar2).Value = txtManv.Text;
                    cmd.Parameters.Add("HoTen", OracleDbType.Varchar2).Value = txtHoten.Text;
                    cmd.Parameters.Add("ChucVu", OracleDbType.Varchar2).Value = txtCV.Text;
                    cmd.Parameters.Add("SDT", OracleDbType.Varchar2).Value = txtSDT.Text;
                    cmd.Parameters.Add("Email", OracleDbType.Varchar2).Value = txtEmail.Text;

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Sửa thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Loaddsnv();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa nhân viên: " + ex.Message);
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtManv.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (con = new OracleConnection(_cnn_oracle))
                {
                    con.Open();
                    string query = "DELETE FROM NhanVien WHERE MaNV = :MaNV";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("MaNV", OracleDbType.Varchar2).Value = txtManv.Text;

                        try
                        {
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Loaddsnv();
                                btnReset.PerformClick();
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message);
                        }
                    }
                }
            }
        }
    }
}
