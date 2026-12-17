namespace bai01_hethongquanlysv
{
    partial class FormQuanLyKhoaHoc
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMaKH;
        private Label lblTenKH;
        private Label lblSoTinChi;
        private Label lblDanhSach;
        private TextBox txtMaKhoaHoc;
        private TextBox txtTenKhoaHoc;
        private NumericUpDown numSoTinChi;
        private Button btnThemKhoaHoc;
        private ListBox lstKhoaHoc;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormQuanLyKhoaHoc));
            lblMaKH = new Label();
            lblTenKH = new Label();
            lblSoTinChi = new Label();
            lblDanhSach = new Label();
            txtMaKhoaHoc = new TextBox();
            txtTenKhoaHoc = new TextBox();
            numSoTinChi = new NumericUpDown();
            btnThemKhoaHoc = new Button();
            lstKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Location = new Point(24, 24);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(79, 15);
            lblMaKH.TabIndex = 0;
            lblMaKH.Text = "Mã khóa học:";
            // 
            // lblTenKH
            // 
            lblTenKH.AutoSize = true;
            lblTenKH.Location = new Point(24, 58);
            lblTenKH.Name = "lblTenKH";
            lblTenKH.Size = new Size(81, 15);
            lblTenKH.TabIndex = 2;
            lblTenKH.Text = "Tên khóa học:";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(24, 92);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(59, 15);
            lblSoTinChi.TabIndex = 4;
            lblSoTinChi.Text = "Số tín chỉ:";
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDanhSach.Location = new Point(24, 132);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(119, 15);
            lblDanhSach.TabIndex = 7;
            lblDanhSach.Text = "Danh sách khóa học:";
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Location = new Point(125, 21);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(180, 23);
            txtMaKhoaHoc.TabIndex = 1;
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Location = new Point(125, 55);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(290, 23);
            txtTenKhoaHoc.TabIndex = 3;
            // 
            // numSoTinChi
            // 
            numSoTinChi.Location = new Point(125, 90);
            numSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoTinChi.Name = "numSoTinChi";
            numSoTinChi.Size = new Size(70, 23);
            numSoTinChi.TabIndex = 5;
            numSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemKhoaHoc
            // 
            btnThemKhoaHoc.BackColor = Color.SeaGreen;
            btnThemKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnThemKhoaHoc.ForeColor = Color.White;
            btnThemKhoaHoc.Location = new Point(215, 89);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(110, 26);
            btnThemKhoaHoc.TabIndex = 6;
            btnThemKhoaHoc.Text = "+ Thêm";
            btnThemKhoaHoc.UseVisualStyleBackColor = false;
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Location = new Point(24, 156);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(391, 154);
            lstKhoaHoc.TabIndex = 8;
            // 
            // FormQuanLyKhoaHoc
            // 
            ClientSize = new Size(440, 345);
            Controls.Add(lblMaKH);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(lblTenKH);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(lblSoTinChi);
            Controls.Add(numSoTinChi);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(lblDanhSach);
            Controls.Add(lstKhoaHoc);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)numSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}