using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShopBanHangDienTu
{
    public partial class FormThanhToan : Form
    {
        string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";
        OracleConnection con;

        public FormThanhToan()
        {
            InitializeComponent();
        }

        private void Loadtt()
        {
            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string cl = "SELECT * FROM ThanhToan";
                OracleDataAdapter da = new OracleDataAdapter(cl, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["colMatt"].DataPropertyName = "MaTT";
                dataGridView1.Columns["colHt"].DataPropertyName = "HinhThuc";
                dataGridView1.Columns["colNgaytt"].DataPropertyName = "NgayTT";
                dataGridView1.Columns["colSotien"].DataPropertyName = "SoTien";
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMatt.Clear();
            txtHT.Clear();
            txtst.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatt.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = "INSERT INTO ThanhToan (MaTT, HinhThuc, NgayTT, SoTien) VALUES (:Matt, :hinhthuc, :ngaytt, :st)";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add("Matt", OracleDbType.Varchar2).Value = txtMatt.Text;
                    cmd.Parameters.Add("hinhthuc", OracleDbType.Varchar2).Value = txtHT.Text;
                    cmd.Parameters.Add("ngaytt", OracleDbType.Date).Value = dtBirth.Value.Date;
                    cmd.Parameters.Add("st", OracleDbType.Decimal).Value = decimal.TryParse(txtst.Text, out var temp) ? temp : 0;

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Thêm phương thức thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Loadtt();
                        btnReset.PerformClick();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm phương thức: " + ex.Message);
                    }
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatt.Text))
            {
                MessageBox.Show("Vui lòng chọn phương thức cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string query = "UPDATE ThanhToan SET HinhThuc = :ht, NgayTT = :ngaytt, SoTien = :st WHERE MaTT = :Matt";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add("Matt", OracleDbType.Varchar2).Value = txtMatt.Text;
                    cmd.Parameters.Add("ht", OracleDbType.Varchar2).Value = txtHT.Text;
                    cmd.Parameters.Add("ngaytt", OracleDbType.Date).Value = dtBirth.Value.Date;
                    cmd.Parameters.Add("st", OracleDbType.Decimal).Value = decimal.TryParse(txtst.Text, out var temp) ? temp : 0;

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Sửa phương thức thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Loadtt();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy phương thức cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa phương thức: " + ex.Message);
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatt.Text))
            {
                MessageBox.Show("Vui lòng chọn phương thức cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa phương thức này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (con = new OracleConnection(_cnn_oracle))
                {
                    con.Open();
                    string query = "DELETE FROM ThanhToan WHERE MaTT = :Matt";
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add("Matt", OracleDbType.Varchar2).Value = txtMatt.Text;

                        try
                        {
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                MessageBox.Show("Xóa phương thức thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Loadtt();
                                btnReset.PerformClick();
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy phương thức cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi xóa phương thức: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void FormThanhToan_Load(object sender, EventArgs e)
        {
            Loadtt();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow data = dataGridView1.Rows[e.RowIndex];
                txtMatt.Text = data.Cells["colMatt"].Value.ToString();
                txtHT.Text = data.Cells["colHt"].Value.ToString();
                txtst.Text = data.Cells["colSotien"].Value.ToString();

                if (data.Cells["colNgaytt"].Value != null && data.Cells["colNgaytt"].Value != DBNull.Value)
                {
                    dtBirth.Value = Convert.ToDateTime(data.Cells["colNgaytt"].Value);
                }
            }
        }
    }
}
