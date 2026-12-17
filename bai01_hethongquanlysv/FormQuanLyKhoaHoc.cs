namespace bai01_hethongquanlysv
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
        }

        private void btnThemKhoaHoc_Click(object sender, EventArgs e)
        {
            string ma = txtMaKhoaHoc.Text.Trim();
            string ten = txtTenKhoaHoc.Text.Trim();
            int tinChi = (int)numSoTinChi.Value;

            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã và tên khóa học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstKhoaHoc.Items.Add($"{ma} - {ten} ({tinChi} tín chỉ)");
            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            numSoTinChi.Value = 1;
            txtMaKhoaHoc.Focus();
        }
    }
}