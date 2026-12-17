namespace bai02_QUẢN_LÝ_SINH_VIÊN
{
    public class SinhVien
    {
        public string MaSV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; } = new DateTime(2000, 1, 1);
        public string GioiTinh { get; set; } = "Nam";
        public string Khoa { get; set; } = "Công nghệ thông tin";
        public double? DiemTB { get; set; }
    }
}