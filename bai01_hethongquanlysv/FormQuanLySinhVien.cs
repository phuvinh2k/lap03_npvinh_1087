namespace bai01_hethongquanlysv
{
    public partial class FormQuanLySinhVien : Form
    {
        public FormQuanLySinhVien()
        {
            InitializeComponent();
            NapDuLieuMau();
        }

        private void NapDuLieuMau()
        {
            dgvSinhVien.Rows.Add("SV001", "Nguyễn Văn An", "12/05/2003", "Nam", "Công nghệ thông tin", "8.2");
            dgvSinhVien.Rows.Add("SV002", "Trần Thị Bích", "20/08/2003", "Nữ", "Quản trị kinh doanh", "7.5");
            dgvSinhVien.Rows.Add("SV003", "Lê Văn Cường", "15/01/2004", "Nam", "Kỹ thuật Công trình", "Chưa có");
            CapNhatTongSo();
        }

        private void CapNhatTongSo()
        {
            int hienThi = 0;
            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.Visible) hienThi++;
            }
            lblTongSV.Text = $"Tổng số sinh viên: {hienThi}";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaSV.Text.Trim();
            string ten = txtHoTen.Text.Trim();
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gioiTinh = rdoNu.Checked ? "Nữ" : "Nam";
            string diem = string.IsNullOrWhiteSpace(txtDiemTB.Text) ? "Chưa có" : txtDiemTB.Text.Trim();

            dgvSinhVien.Rows.Add(
                ma,
                ten,
                dtpNgaySinh.Value.ToString("dd/MM/yyyy"),
                gioiTinh,
                cboKhoa.Text,
                diem
            );
            CapNhatTongSo();
            btnLamMoi_Click(sender, e);
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null) return;
            var row = dgvSinhVien.CurrentRow;
            row.Cells["MaSV"].Value = txtMaSV.Text.Trim();
            row.Cells["HoTen"].Value = txtHoTen.Text.Trim();
            row.Cells["NgaySinh"].Value = dtpNgaySinh.Value.ToString("dd/MM/yyyy");
            row.Cells["GioiTinh"].Value = rdoNu.Checked ? "Nữ" : "Nam";
            row.Cells["Khoa"].Value = cboKhoa.Text;
            row.Cells["DiemTB"].Value = string.IsNullOrWhiteSpace(txtDiemTB.Text) ? "Chưa có" : txtDiemTB.Text.Trim();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow == null) return;
            dgvSinhVien.Rows.Remove(dgvSinhVien.CurrentRow);
            CapNhatTongSo();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            txtMaSV.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                bool khop = string.IsNullOrEmpty(tuKhoa) ||
                    (row.Cells["MaSV"].Value?.ToString()?.ToLower().Contains(tuKhoa) ?? false) ||
                    (row.Cells["HoTen"].Value?.ToString()?.ToLower().Contains(tuKhoa) ?? false) ||
                    (row.Cells["Khoa"].Value?.ToString()?.ToLower().Contains(tuKhoa) ?? false);
                row.Visible = khop;
            }
            CapNhatTongSo();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSinhVien.Rows[e.RowIndex];
            txtMaSV.Text = row.Cells["MaSV"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            if (DateTime.TryParseExact(row.Cells["NgaySinh"].Value?.ToString(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ns))
            {
                dtpNgaySinh.Value = ns;
            }
            string gt = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            rdoNu.Checked = gt == "Nữ";
            rdoNam.Checked = gt != "Nữ";
            cboKhoa.Text = row.Cells["Khoa"].Value?.ToString() ?? "";
            string diem = row.Cells["DiemTB"].Value?.ToString() ?? "";
            txtDiemTB.Text = diem == "Chưa có" ? "" : diem;
        }
    }
}