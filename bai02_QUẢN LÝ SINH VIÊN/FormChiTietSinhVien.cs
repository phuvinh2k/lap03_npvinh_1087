using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace bai02_QUẢN_LÝ_SINH_VIÊN
{
    public partial class FormChiTietSinhVien : Form
    {
        private readonly bool _isSua;
        private readonly HashSet<string> _danhSachMaSVHienCo;

        public SinhVien KetQuaSinhVien { get; private set; }

        public FormChiTietSinhVien(SinhVien? sinhVienSua, List<string> danhSachMaSVHienCo)
        {
            InitializeComponent();

            _danhSachMaSVHienCo = new HashSet<string>(
                danhSachMaSVHienCo ?? new List<string>(),
                StringComparer.OrdinalIgnoreCase);

            if (sinhVienSua != null)
            {
                _isSua = true;
                Text = "Sửa thông tin sinh viên";
                txtMaSV.Text = sinhVienSua.MaSV;
                txtMaSV.ReadOnly = true;
                txtHoTen.Text = sinhVienSua.HoTen;
                dtpNgaySinh.Value = sinhVienSua.NgaySinh;
                rdoNu.Checked = sinhVienSua.GioiTinh == "Nữ";
                rdoNam.Checked = sinhVienSua.GioiTinh != "Nữ";
                cboKhoa.Text = sinhVienSua.Khoa;
                txtDiemTB.Text = sinhVienSua.DiemTB.HasValue
                    ? sinhVienSua.DiemTB.Value.ToString(CultureInfo.InvariantCulture)
                    : string.Empty;

                KetQuaSinhVien = new SinhVien
                {
                    MaSV = sinhVienSua.MaSV,
                    HoTen = sinhVienSua.HoTen,
                    NgaySinh = sinhVienSua.NgaySinh,
                    GioiTinh = sinhVienSua.GioiTinh,
                    Khoa = sinhVienSua.Khoa,
                    DiemTB = sinhVienSua.DiemTB
                };
            }
            else
            {
                _isSua = false;
                Text = "Thêm sinh viên mới";
                dtpNgaySinh.Value = new DateTime(2000, 1, 1);
                rdoNam.Checked = true;
                cboKhoa.SelectedIndex = 0;
                KetQuaSinhVien = new SinhVien();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diemText = txtDiemTB.Text.Trim();

            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Mã SV không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Họ và tên không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (!_isSua && _danhSachMaSVHienCo.Contains(maSV))
            {
                MessageBox.Show($"Mã SV '{maSV}' đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }

            double? diemTB = null;
            if (!string.IsNullOrEmpty(diemText))
            {
                if (!double.TryParse(diemText, NumberStyles.Any, CultureInfo.InvariantCulture, out double d) &&
                    !double.TryParse(diemText, NumberStyles.Any, CultureInfo.CurrentCulture, out d))
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng 0–10!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return;
                }

                if (d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải nằm trong khoảng từ 0 đến 10!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return;
                }

                diemTB = d;
            }

            KetQuaSinhVien = new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNu.Checked ? "Nữ" : "Nam",
                Khoa = cboKhoa.Text,
                DiemTB = diemTB
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}