using bai02_QUẢN_LÝ_SINH_VIÊN;

namespace bai02_QUẢN_LÝ_SINH_VIÊN
{
    partial class FormChiTietSinhVien
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMaSV;
        private Label lblHoTen;
        private Label lblNgaySinh;
        private Label lblGioiTinh;
        private Label lblKhoa;
        private Label lblDiemTB;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private DateTimePicker dtpNgaySinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private ComboBox cboKhoa;
        private TextBox txtDiemTB;
        private Button btnLuu;
        private Button btnHuy;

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
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();

            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(24, 24);
            lblMaSV.Text = "Mã SV:";

            txtMaSV.Location = new Point(120, 21);
            txtMaSV.Size = new Size(210, 23);

            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(24, 60);
            lblHoTen.Text = "Họ và tên:";

            txtHoTen.Location = new Point(120, 57);
            txtHoTen.Size = new Size(210, 23);

            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(24, 96);
            lblNgaySinh.Text = "Ngày sinh:";

            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(120, 93);
            dtpNgaySinh.Size = new Size(130, 23);

            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(24, 132);
            lblGioiTinh.Text = "Giới tính:";

            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Location = new Point(120, 131);
            rdoNam.Text = "Nam";

            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(185, 131);
            rdoNu.Text = "Nữ";

            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(24, 168);
            lblKhoa.Text = "Khoa:";

            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kỹ thuật Công trình"
            });
            cboKhoa.SelectedIndex = 0;
            cboKhoa.Location = new Point(120, 165);
            cboKhoa.Size = new Size(210, 23);

            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(24, 204);
            lblDiemTB.Text = "Điểm TB:";

            txtDiemTB.Location = new Point(120, 201);
            txtDiemTB.Size = new Size(100, 23);

            btnLuu.BackColor = Color.SeaGreen;
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Location = new Point(120, 245);
            btnLuu.Size = new Size(95, 32);
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;

            btnHuy.BackColor = Color.DimGray;
            btnHuy.ForeColor = Color.White;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(225, 245);
            btnHuy.Size = new Size(95, 32);
            btnHuy.Text = "Hủy";

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
            ClientSize = new Size(365, 300);
            Controls.AddRange(new Control[]
            {
                lblMaSV, txtMaSV,
                lblHoTen, txtHoTen,
                lblNgaySinh, dtpNgaySinh,
                lblGioiTinh, rdoNam, rdoNu,
                lblKhoa, cboKhoa,
                lblDiemTB, txtDiemTB,
                btnLuu, btnHuy
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChiTietSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông tin sinh viên";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
