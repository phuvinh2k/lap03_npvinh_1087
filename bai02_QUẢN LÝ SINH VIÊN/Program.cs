namespace bai02_QUẢN_LÝ_SINH_VIÊN
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormDanhSachSinhVien());
        }
    }
}