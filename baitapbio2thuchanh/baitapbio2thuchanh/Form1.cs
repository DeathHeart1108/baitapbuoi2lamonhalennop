using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace baitapbio2thuchanh
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Gắn sự kiện
            this.Load += Form1_Load;
            btnThemSua.Click += btnThemSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            cboKhoaLoc.SelectedIndexChanged += cboKhoaLoc_SelectedIndexChanged;
            dgvSV.CellClick += dgvSV_CellClick;
            this.FormClosing += Form1_FormClosing;
            chkDarkMode.CheckedChanged += ChkDarkMode_CheckedChanged;
            chkNam.CheckedChanged += chkNam_CheckedChanged;
            chkNu.CheckedChanged += chkNu_CheckedChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Khởi tạo ComboBox Khoa
            cboKhoa.Items.Clear();
            cboKhoa.Items.AddRange(new string[] { "QTKD", "CNTT", "NNA" });
            cboKhoa.SelectedItem = "QTKD";

            // Khởi tạo ComboBox lọc khoa
            cboKhoaLoc.Items.Clear();
            cboKhoaLoc.Items.Add("Tất cả");
            cboKhoaLoc.Items.AddRange(new string[] { "QTKD", "CNTT", "NNA" });
            cboKhoaLoc.SelectedIndex = 0;

            // Khởi tạo TextBox tổng nam/nữ
            txtTongNam.Text = "0";
            txtTongNu.Text = "0";
            txtTongNam.Enabled = false;
            txtTongNu.Enabled = false;

            // Khởi tạo DataGridView
            dgvSV.Columns.Clear();
            dgvSV.Columns.Add("colMSSV", "MSSV");
            dgvSV.Columns.Add("colHoTen", "Họ Tên");
            dgvSV.Columns.Add("colGioiTinh", "Giới tính");
            dgvSV.Columns.Add("colDTB", "Điểm TB");
            dgvSV.Columns.Add("colKhoa", "Khoa");
            dgvSV.Columns.Add("colRank", "Xếp hạng");

            dgvSV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSV.MultiSelect = false;

            chkNam.Checked = false;
            chkNu.Checked = false;

            // Load dữ liệu mẫu
            LoadSampleData();
        }

        private void ChkDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            bool dark = chkDarkMode.Checked;

            Color backForm = dark ? Color.FromArgb(45, 45, 48) : SystemColors.Control;
            Color foreForm = dark ? Color.White : SystemColors.ControlText;

            this.BackColor = backForm;

            foreach (Control c in this.Controls)
                UpdateControlTheme(c, backForm, foreForm, dark);

            Label9.ForeColor = dark ? Color.White : Color.FromArgb(0, 120, 215);
        }

        private void UpdateControlTheme(Control c, Color back, Color fore, bool dark)
        {
            if (c is Panel || c is TabPage)
            {
                foreach (Control child in c.Controls)
                    UpdateControlTheme(child, back, fore, dark);
            }
            else if (c is TextBox || c is ComboBox || c is MaskedTextBox)
            {
                c.BackColor = Color.White;
                c.ForeColor = Color.Black;
            }
            else if (!(c is DataGridView))
            {
                c.BackColor = back;
                c.ForeColor = fore;
            }
        }

        private void chkNam_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNam.Checked) chkNu.Checked = false;
        }

        private void chkNu_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNu.Checked) chkNam.Checked = false;
        }

        private bool ValidateStudentInput(out string mssv, out string hoten, out double dtb)
        {
            mssv = txtMSSV.Text.Trim();
            hoten = txtHoTen.Text.Trim();
            dtb = 0;

            if (string.IsNullOrWhiteSpace(mssv) || string.IsNullOrWhiteSpace(hoten) || string.IsNullOrWhiteSpace(txtDTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!Regex.IsMatch(mssv, @"^\d{10}$"))
            {
                MessageBox.Show("Mã số sinh viên không hợp lệ.\nMã phải là 10 chữ số.", "Lỗi MSSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMSSV.Focus();
                return false;
            }

            if (!double.TryParse(txtDTB.Text.Trim(), out dtb) || dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm TB không hợp lệ (0-10).", "Lỗi Điểm TB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDTB.Focus();
                return false;
            }

            if (!Regex.IsMatch(hoten, @"^[\p{L}\s]{3,100}$"))
            {
                MessageBox.Show("Tên sinh viên không hợp lệ!", "Lỗi Họ Tên", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoTen.Focus();
                return false;
            }

            if (!chkNam.Checked && !chkNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!", "Lỗi Giới Tính", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            if (!ValidateStudentInput(out string mssv, out string hoten, out double dtb)) return;

            string gioitinh = chkNam.Checked ? "Nam" : "Nữ";
            string khoa = cboKhoa.SelectedItem?.ToString() ?? "QTKD";

            int existingRow = -1;
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (row.IsNewRow) continue;
                if ((row.Cells["colMSSV"].Value?.ToString() ?? "") == mssv)
                {
                    existingRow = row.Index;
                    break;
                }
            }

            if (existingRow == -1)
            {
                dgvSV.Rows.Add(mssv, hoten, gioitinh, dtb.ToString("0.##"), khoa, "");
                MessageBox.Show("Thêm mới thành công!", "OK");
            }
            else
            {
                dgvSV.Rows[existingRow].Cells["colHoTen"].Value = hoten;
                dgvSV.Rows[existingRow].Cells["colGioiTinh"].Value = gioitinh;
                dgvSV.Rows[existingRow].Cells["colDTB"].Value = dtb.ToString("0.##");
                dgvSV.Rows[existingRow].Cells["colKhoa"].Value = khoa;
                MessageBox.Show("Cập nhật thành công!", "OK");
            }

            UpdateRank();
            CountGender();
            ResetToDefaultInputs();
        }

        private void ResetToDefaultInputs()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDTB.Clear();
            cboKhoa.SelectedItem = "QTKD";
            chkNam.Checked = false;
            chkNu.Checked = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            if (string.IsNullOrEmpty(mssv))
            {
                MessageBox.Show("Nhập MSSV để xóa!");
                return;
            }

            int foundIndex = -1;
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (row.IsNewRow) continue;
                if ((row.Cells["colMSSV"].Value?.ToString() ?? "") == mssv)
                {
                    foundIndex = row.Index;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                MessageBox.Show("Không tìm thấy MSSV!", "Lỗi");
                return;
            }

            var r = MessageBox.Show($"Xóa sinh viên MSSV={mssv}?", "Xác nhận", MessageBoxButtons.YesNo);
            if (r == DialogResult.Yes)
            {
                dgvSV.Rows.RemoveAt(foundIndex);
                MessageBox.Show("Đã xóa!");
                CountGender();
                UpdateRank();
                ResetToDefaultInputs();
            }
        }

        private void dgvSV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            LoadRowToInputs(e.RowIndex);
        }

        private void LoadRowToInputs(int rowIndex)
        {
            var row = dgvSV.Rows[rowIndex];
            txtMSSV.Text = row.Cells["colMSSV"].Value?.ToString();
            txtHoTen.Text = row.Cells["colHoTen"].Value?.ToString();
            txtDTB.Text = row.Cells["colDTB"].Value?.ToString();

            string gt = row.Cells["colGioiTinh"].Value?.ToString();
            chkNam.Checked = gt == "Nam";
            chkNu.Checked = gt == "Nữ";

            cboKhoa.SelectedItem = row.Cells["colKhoa"].Value?.ToString();
        }

        private void CountGender()
        {
            int nam = 0, nu = 0;
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["colGioiTinh"].Value?.ToString() == "Nam") nam++;
                else nu++;
            }

            txtTongNam.Text = nam.ToString();
            txtTongNu.Text = nu.ToString();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Nhập tên hoặc MSSV để tìm!");
                return;
            }

            bool found = false;
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (row.IsNewRow) continue;
                string mssv = row.Cells["colMSSV"].Value?.ToString().ToLower();
                string hoten = row.Cells["colHoTen"].Value?.ToString().ToLower();

                if (mssv.Contains(keyword) || hoten.Contains(keyword))
                {
                    row.Visible = true;
                    found = true;
                }
                else row.Visible = false;
            }

            if (!found) MessageBox.Show("Không tìm thấy!", "Kết quả");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            foreach (DataGridViewRow row in dgvSV.Rows)
                if (!row.IsNewRow) row.Visible = true;
        }

        private void cboKhoaLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cboKhoaLoc.SelectedItem?.ToString();
            foreach (DataGridViewRow row in dgvSV.Rows)
            {
                if (row.IsNewRow) continue;
                if (selected == "Tất cả") row.Visible = true;
                else row.Visible = row.Cells["colKhoa"].Value?.ToString() == selected;
            }

            UpdateRank();
        }

        private void UpdateRank()
        {
            var visibleRows = dgvSV.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow && r.Visible)
                .OrderByDescending(r => double.Parse(r.Cells["colDTB"].Value.ToString()))
                .ToList();

            int rank = 1;
            foreach (var row in visibleRows)
            {
                row.Cells["colRank"].Value = rank;
                rank++;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            var r = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo);
            if (r == DialogResult.No) e.Cancel = true;
        }

        private void LoadSampleData()
        {
            var sampleData = new List<(string MSSV, string HoTen, string GioiTinh, double DTB, string Khoa)>
            {
                ("2018000001", "Nguyen Van A", "Nam", 8.5, "QTKD"),
                ("2018000002", "Tran Thi B", "Nữ", 7.2, "CNTT"),
                ("2018000003", "Le Van C", "Nam", 9.0, "NNA"),
                ("2018000004", "Pham Thi D", "Nữ", 6.5, "QTKD"),
                ("2018000005", "Hoang Van E", "Nam", 5.8, "CNTT"),
                ("2018000006", "Vu Thi F", "Nữ", 8.1, "NNA"),
                ("2018000007", "Dang Van G", "Nam", 7.7, "QTKD"),
                ("2018000008", "Bui Thi H", "Nữ", 9.2, "CNTT"),
                ("2018000009", "Do Van I", "Nam", 6.0, "NNA"),
                ("2018000010", "Nguyen Thi J", "Nữ", 8.8, "QTKD"),
                ("2018000011", "Tran Van K", "Nam", 7.0, "CNTT"),
                ("2018000012", "Le Thi L", "Nữ", 5.5, "NNA"),
                ("2018000013", "Pham Van M", "Nam", 6.9, "QTKD"),
                ("2018000014", "Ho Thi N", "Nữ", 7.5, "CNTT"),
                ("2018000015", "Vu Van O", "Nam", 9.1, "NNA"),
                ("2018000016", "Dang Thi P", "Nữ", 6.8, "QTKD"),
                ("2018000017", "Bui Van Q", "Nam", 8.0, "CNTT"),
                ("2018000018", "Do Thi R", "Nữ", 7.3, "NNA"),
                ("2018000019", "Nguyen Van S", "Nam", 6.2, "QTKD"),
                ("2018000020", "Tran Thi T", "Nữ", 8.6, "CNTT"),
                ("2018000021", "Le Van U", "Nam", 7.9, "NNA"),
                ("2018000022", "Pham Thi V", "Nữ", 6.7, "QTKD"),
                ("2018000023", "Hoang Van W", "Nam", 9.3, "CNTT"),
                ("2018000024", "Vu Thi X", "Nữ", 7.1, "NNA"),
                ("2018000025", "Dang Van Y", "Nam", 8.4, "QTKD"),
                ("2018000026", "Bui Thi Z", "Nữ", 6.0, "CNTT"),
                ("2018000027", "Do Van AA", "Nam", 7.6, "NNA"),
                ("2018000028", "Nguyen Thi BB", "Nữ", 8.9, "QTKD"),
                ("2018000029", "Tran Van CC", "Nam", 5.7, "CNTT"),
                ("2018000030", "Le Thi DD", "Nữ", 9.0, "NNA"),
            };

            foreach (var sv in sampleData)
            {
                dgvSV.Rows.Add(sv.MSSV, sv.HoTen, sv.GioiTinh, sv.DTB.ToString("0.##"), sv.Khoa, "");
            }

            UpdateRank();
            CountGender();
        }
    }
}