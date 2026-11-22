using ShopBanHangDienTu;
using System;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Khởi tạo ApiService
        ApiService api = new ApiService();

        // Truyền vào LoginForm
        Application.Run(new LoginForm(api));
    }
}
