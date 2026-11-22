//using Microsoft.Data.SqlClient;
//using System.Windows.Forms;

//namespace ShopBanHangDienTu
//{
//    public partial class Form1 : Form
//    {
//        string _cnn = "Data Source=DESKTOP-J4E6NRC;Initial Catalog=ql_banhang;Integrated Security=True;TrustServerCertificate=True";
//        public Form1()
//        {
//            InitializeComponent();
//        }


//        private void Form1_Load(object sender, EventArgs e)
//        {

//        }

//        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
//            {
//                e.Cancel = true;
//            }
//        }

//        private void btnLogin_Click(object sender, EventArgs e)
//        {
//            string tenDN = txtDangnhap.Text.Trim();
//            string mk = txtMK.Text.Trim();

//            if (tenDN == "" || mk == "")
//            {
//                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }


//            using (SqlConnection con = new SqlConnection(_cnn))
//            {
//                try
//                {
//                    con.Open();
//                    string sql = "select count(*) from TaiKhoan where TenDangNhap = @ten and MatKhau = @mk";
//                    SqlCommand cmd = new SqlCommand(sql, con);
//                    cmd.Parameters.AddWithValue("@ten", tenDN);
//                    cmd.Parameters.AddWithValue("@mk", mk);

//                    int cnt = (int)cmd.ExecuteScalar();

//                    if (cnt > 0)
//                    {
//                        MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

//                        FormMain f = new FormMain();
//                        f.Show();
//                        this.Hide();
//                    }
//                    else
//                    {
//                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
//                }
//            }

//        }

//    }
//}