using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace bai02_QUẢN_LÝ_SINH_VIÊN
{
    public partial class FormDanhSachSinhVien : Form
    {
        private readonly BindingList<SinhVien> _danhSachSinhVien = new BindingList<SinhVien>();

        public FormDanhSachSinhVien()
        {
            InitializeComponent();
            dgvSinhVien.DataSource = _danhSachSinhVien;
            NapDuLieuMau();
        }

        private void NapDuLieuMau()
        {
            _danhSachSinhVien.Add(new SinhVien
            {
                MaSV = "SV001",
                HoTen = "Nguyễn Văn An",
                NgaySinh = new DateTime(2003, 5, 12),
                GioiTinh = "Nam",
                Khoa = "Công nghệ thông tin",
                DiemTB = 8.2
            });
            _danhSachSinhVien.Add(new SinhVien
            {
                MaSV = "SV002",
                HoTen = "Trần Thị Bích",
                NgaySinh = new DateTime(2003, 8, 20),
                GioiTinh = "Nữ",
                Khoa = "Quản trị kinh doanh",
                DiemTB = 7.5
            });
            _danhSachSinhVien.Add(new SinhVien
            {
                MaSV = "SV003",
                HoTen = "Lê Văn Cường",
                NgaySinh = new DateTime(2004, 1, 15),
                GioiTinh = "Nam",
                Khoa = "Kỹ thuật Công trình",
                DiemTB = null
            });

            CapNhatTongSo();
        }

        private void CapNhatTongSo()
        {
            lblTongSo.Text = $"Tổng số sinh viên: {_danhSachSinhVien.Count}";
        }

        private List<string> LayDanhSachMaSV()
        {
            return _danhSachSinhVien.Select(sv => sv.MaSV).ToList();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            using var frm = new FormChiTietSinhVien(null, LayDanhSachMaSV());
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                _danhSachSinhVien.Add(frm.KetQuaSinhVien);
                CapNhatTongSo();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new FormChiTietSinhVien(svChon, LayDanhSachMaSV());
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                svChon.HoTen = frm.KetQuaSinhVien.HoTen;
                svChon.NgaySinh = frm.KetQuaSinhVien.NgaySinh;
                svChon.GioiTinh = frm.KetQuaSinhVien.GioiTinh;
                svChon.Khoa = frm.KetQuaSinhVien.Khoa;
                svChon.DiemTB = frm.KetQuaSinhVien.DiemTB;

                dgvSinhVien.Refresh();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not SinhVien svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc muốn xóa sinh viên '{svChon.MaSV} - {svChon.HoTen}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                _danhSachSinhVien.Remove(svChon);
                CapNhatTongSo();
            }
        }

        private void dgvSinhVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvSinhVien.Columns[e.ColumnIndex].Name == "DiemTB")
            {
                if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                {
                    e.Value = "Chưa có";
                    e.FormattingApplied = true;
                }
            }
        }
    }
}