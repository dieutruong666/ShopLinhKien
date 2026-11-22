using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;

namespace ShopBanHangDienTu
{
    public class ApiService
    {
        private string _lastOtp = "123456";
        private string _cnn_oracle = "User Id=sys;Password=sys;Data Source=localhost:1521/XE";

        // Gửi OTP
        public async Task<string> RequestOtpAsync(string email, string password)
        {
            await Task.Delay(300);

            // === MOCK TEST: test@gmail.com / 123 ===
            if (email == "test@gmail.com" && password == "123")
                return "OTP_SENT";

            // Nếu muốn check password Oracle, uncomment
            /*
            using(var con = new OracleConnection(_cnn_oracle))
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=:u AND MatKhau=:p";
                var cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add("u", OracleDbType.Varchar2).Value = email;
                cmd.Parameters.Add("p", OracleDbType.Varchar2).Value = password;
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if(count==0) return "WRONG_PASSWORD";
            }
            */

            return "WRONG_PASSWORD"; // tất cả email khác đều sai
        }

        // Xác thực OTP
        public async Task<string?> VerifyOtpAsync(string email, string otp)
        {
            await Task.Delay(300);
            return otp == _lastOtp ? Guid.NewGuid().ToString() : null;
        }

        // Đăng ký
        public async Task<string> RegisterAsync(string email, string password)
        {
            await Task.Delay(300);

            using (var con = new OracleConnection(_cnn_oracle))
            {
                con.Open();

                // Kiểm tra tồn tại
                string checkSql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=:u";
                var cmdCheck = new OracleCommand(checkSql, con);
                cmdCheck.Parameters.Add("u", OracleDbType.Varchar2).Value = email;
                int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                if (count > 0) return "EXISTS";

                // Thêm mới
                string sql = "INSERT INTO TaiKhoan(TenDangNhap, MatKhau) VALUES(:u, :p)";
                var cmd = new OracleCommand(sql, con);
                cmd.Parameters.Add("u", OracleDbType.Varchar2).Value = email;
                cmd.Parameters.Add("p", OracleDbType.Varchar2).Value = password;
                cmd.ExecuteNonQuery();
            }

            return "OK";
        }

        // Lấy đơn hàng demo
        public async Task<List<Order>> GetOrdersAsync(string token)
        {
            await Task.Delay(300);
            return new List<Order>
            {
                new Order{ Id=1, CustomerName="Nguyễn Văn A", Address="TPHCM", Total=1500000, Status="Đang giao"},
                new Order{ Id=2, CustomerName="Trần Thị B", Address="Hà Nội", Total=820000, Status="Hoàn tất"},
            };
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public double Total { get; set; }
        public string Status { get; set; }
    }
}
