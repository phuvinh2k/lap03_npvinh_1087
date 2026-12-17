namespace bai02_QUẢN_LÝ_SINH_VIÊN
{
    partial class FormDanhSachSinhVien
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnThemMoi;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvSinhVien;
        private Label lblTongSo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnThemMoi = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvSinhVien = new DataGridView();
            lblTongSo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            btnThemMoi.BackColor = Color.SeaGreen;
            btnThemMoi.ForeColor = Color.White;
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.Location = new Point(16, 14);
            btnThemMoi.Size = new Size(105, 34);
            btnThemMoi.Text = "+ Thêm mới";
            btnThemMoi.Click += btnThemMoi_Click;

            btnSua.BackColor = Color.DodgerBlue;
            btnSua.ForeColor = Color.White;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Location = new Point(129, 14);
            btnSua.Size = new Size(95, 34);
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;

            btnXoa.BackColor = Color.Crimson;
            btnXoa.ForeColor = Color.White;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Location = new Point(232, 14);
            btnXoa.Size = new Size(95, 34);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;

            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Location = new Point(16, 60);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(680, 270);
            dgvSinhVien.CellFormatting += dgvSinhVien_CellFormatting;

            var colMaSV = new DataGridViewTextBoxColumn
            {
                Name = "MaSV",
                HeaderText = "Mã SV",
                DataPropertyName = "MaSV"
            };
            var colHoTen = new DataGridViewTextBoxColumn
            {
                Name = "HoTen",
                HeaderText = "Họ và Tên",
                DataPropertyName = "HoTen"
            };
            var colNgaySinh = new DataGridViewTextBoxColumn
            {
                Name = "NgaySinh",
                HeaderText = "Ngày sinh",
                DataPropertyName = "NgaySinh",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            };
            var colGioiTinh = new DataGridViewTextBoxColumn
            {
                Name = "GioiTinh",
                HeaderText = "Giới tính",
                DataPropertyName = "GioiTinh"
            };
            var colKhoa = new DataGridViewTextBoxColumn
            {
                Name = "Khoa",
                HeaderText = "Khoa",
                DataPropertyName = "Khoa"
            };
            var colDiemTB = new DataGridViewTextBoxColumn
            {
                Name = "DiemTB",
                HeaderText = "Điểm TB",
                DataPropertyName = "DiemTB"
            };

            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[]
            {
                colMaSV, colHoTen, colNgaySinh, colGioiTinh, colKhoa, colDiemTB
            });

            lblTongSo.AutoSize = true;
            lblTongSo.Font = new Font(Font, FontStyle.Bold);
            lblTongSo.ForeColor = Color.DodgerBlue;
            lblTongSo.Location = new Point(16, 342);
            lblTongSo.Text = "Tổng số sinh viên: 0";

            ClientSize = new Size(712, 375);
            Controls.AddRange(new Control[]
            {
                btnThemMoi, btnSua, btnXoa, dgvSinhVien, lblTongSo
            });
            Name = "FormDanhSachSinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Danh Sách Sinh Viên";

            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}