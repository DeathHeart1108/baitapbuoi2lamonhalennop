using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitapbio2thuchanh
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            btnCong.Click += btnCong_Click;
            btnTru.Click += btnTru_Click;
            btnNhan.Click += btnNhan_Click;
            btnChia.Click += btnChia_Click;
        }

        private bool ValidateAndParse(string text, string fieldName, out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show($"{fieldName} không được để trống.\nVui lòng nhập một số (hỗ trợ số nguyên, số âm, số thập phân).",
                    "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Try parse with invariant culture tolerant of '.' or ',' depending on system
            if (!double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.CurrentCulture, out value))
            {
                // Try with invariant (in case user used '.' while culture expects ',')
                if (!double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value))
                {
                    MessageBox.Show($"{fieldName} không hợp lệ.\nChỉ được nhập số nguyên, số âm hoặc số thập phân.\nVí dụ hợp lệ: 123, -5, 3.14",
                        "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            if (!ValidateAndParse(txtSoA.Text.Trim(), "Số A", out double a)) return;
            if (!ValidateAndParse(txtSoB.Text.Trim(), "Số B", out double b)) return;

            double res = a + b;
            txtKetQua.Text = res.ToString();
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            if (!ValidateAndParse(txtSoA.Text.Trim(), "Số A", out double a)) return;
            if (!ValidateAndParse(txtSoB.Text.Trim(), "Số B", out double b)) return;

            double res = a - b;
            txtKetQua.Text = res.ToString();
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            if (!ValidateAndParse(txtSoA.Text.Trim(), "Số A", out double a)) return;
            if (!ValidateAndParse(txtSoB.Text.Trim(), "Số B", out double b)) return;

            double res = a * b;
            txtKetQua.Text = res.ToString();
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            if (!ValidateAndParse(txtSoA.Text.Trim(), "Số A", out double a)) return;
            if (!ValidateAndParse(txtSoB.Text.Trim(), "Số B", out double b)) return;

            if (Math.Abs(b) < double.Epsilon)
            {
                MessageBox.Show("Lỗi toán học: Không thể chia cho 0.\nHãy nhập một giá trị khác 0 cho Số B.", "Chia cho 0", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double res = a / b;
            txtKetQua.Text = res.ToString();
        }

        private void btnChangeStyle_Click(object sender, EventArgs e)
        {
            // ví dụ đổi màu background và kích thước các button (để giáo viên thấy UI có thể tùy chỉnh)
            this.BackColor = System.Drawing.Color.AliceBlue;
            btnCong.Width += 4;
            btnTru.Width += 4;
            btnNhan.Width += 4;
            btnChia.Width += 4;
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}