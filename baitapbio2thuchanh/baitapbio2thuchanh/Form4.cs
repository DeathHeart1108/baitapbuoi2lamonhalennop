using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace baitapbio2thuchanh
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            SetupListView();

            btnThemCapNhat.Click += btnThemCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnThoat.Click += btnThoat_Click;
            KhoiTaoDuLieuMau();

            lvTaiKhoan.SelectedIndexChanged += lvTaiKhoan_SelectedIndexChanged;
        }

        private void KhoiTaoDuLieuMau()
        {
            lvTaiKhoan.Items.Clear();

            Random random = new Random();
            string[] hoTenDem = { "Nguyễn Văn", "Trần Thị", "Lê Đình", "Phạm Hải", "Huỳnh Thanh" };
            string[] ten = { "An", "Bình", "Cường", "Dung", "Hiếu", "Mai", "Nga", "Tâm" };
            string[] diaChi = { "219/21 Trần Đình Trọng", "123 Đường Số 8, Q.Bình Thạnh", "45 Nguyễn Văn Cừ, Quận 5", "Khu Phố Thắng Lợi, Dĩ An", "Thôn A, Xã B, Huyện C" };

            for (int i = 1; i <= 30; i++)
            {
                string soTaiKhoan = random.Next(10000000, 99999999).ToString();

                string tenKhachHang = hoTenDem[random.Next(hoTenDem.Length)] + " " + ten[random.Next(ten.Length)];

                string diaChiKhachHang = diaChi[random.Next(diaChi.Length)];

                double soTien = random.Next(10, 1000) * 10000;

                ListViewItem newItem = new ListViewItem(i.ToString());
                newItem.SubItems.Add(soTaiKhoan);
                newItem.SubItems.Add(tenKhachHang);
                newItem.SubItems.Add(diaChiKhachHang);
                newItem.SubItems.Add(soTien.ToString("N0"));

                lvTaiKhoan.Items.Add(newItem);
            }

            TinhTongTien();
        }

        private void SetupListView()
        {
            lvTaiKhoan.View = View.Details;
            lvTaiKhoan.FullRowSelect = true;

            lvTaiKhoan.Columns.Add("STT", 50);
            lvTaiKhoan.Columns.Add("Mã tài khoản", 120);
            lvTaiKhoan.Columns.Add("Tên khách hàng", 150);
            lvTaiKhoan.Columns.Add("Địa chỉ", 250);
            lvTaiKhoan.Columns.Add("Số tiền", 120, HorizontalAlignment.Right);
        }

        private bool KiemTraDuLieu(out string soTK, out string tenKH, out string diaChi, out double soTien)
        {
            soTK = txtSoTaiKhoan.Text.Trim();
            tenKH = txtTenKhachHang.Text.Trim();
            diaChi = txtDiaChi.Text.Trim();
            string soTienStr = txtSoTien.Text.Trim();
            soTien = 0;

            if (string.IsNullOrEmpty(soTK) || string.IsNullOrEmpty(tenKH) ||
                string.IsNullOrEmpty(diaChi) || string.IsNullOrEmpty(soTienStr))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thiếu dữ liệu",
                                 MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTaiKhoan.Focus();
                return false;
            }

            if (!double.TryParse(soTienStr, out soTien))
            {
                MessageBox.Show("Số tiền trong tài khoản phải là một giá trị số hợp lệ!", "Sai định dạng",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoTien.Focus();
                return false;
            }

            return true;
        }

        private void TinhTongTien()
        {
            double total = 0;
            foreach (ListViewItem item in lvTaiKhoan.Items)
            {
                string soTienStr = item.SubItems[4].Text.Replace(",", "").Replace(".", "");
                if (double.TryParse(soTienStr, out double soTien))
                {
                    total += soTien;
                }
            }

            lblTongTien.Text = total.ToString("N0") + " VND";
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < lvTaiKhoan.Items.Count; i++)
            {
                lvTaiKhoan.Items[i].Text = (i + 1).ToString();
            }
        }


        private void btnThemCapNhat_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out string soTK, out string tenKH, out string diaChi, out double soTien))
            {
                return;
            }

            ListViewItem existingItem = null;
            foreach (ListViewItem item in lvTaiKhoan.Items)
            {
                if (item.SubItems[1].Text.Equals(soTK, StringComparison.OrdinalIgnoreCase))
                {
                    existingItem = item;
                    break;
                }
            }

            if (existingItem != null)
            {
                existingItem.SubItems[2].Text = tenKH;
                existingItem.SubItems[3].Text = diaChi;
                existingItem.SubItems[4].Text = soTien.ToString("N0");

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                ListViewItem newItem = new ListViewItem((lvTaiKhoan.Items.Count + 1).ToString());
                newItem.SubItems.Add(soTK);
                newItem.SubItems.Add(tenKH);
                newItem.SubItems.Add(diaChi);
                newItem.SubItems.Add(soTien.ToString("N0"));

                lvTaiKhoan.Items.Add(newItem);

                MessageBox.Show("Thêm dữ liệu thành công!", "Thông báo",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            TinhTongTien();
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            string soTKCanXoa = txtSoTaiKhoan.Text.Trim();

            if (string.IsNullOrEmpty(soTKCanXoa))
            {
                MessageBox.Show("Vui lòng nhập Số tài khoản muốn xóa hoặc chọn một dòng trong danh sách.",
                                "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ListViewItem itemCanXoa = null;
            foreach (ListViewItem item in lvTaiKhoan.Items)
            {
                if (item.SubItems[1].Text.Equals(soTKCanXoa, StringComparison.OrdinalIgnoreCase))
                {
                    itemCanXoa = item;
                    break;
                }
            }

            if (itemCanXoa == null)
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tenKH = itemCanXoa.SubItems[2].Text;
            var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản {soTKCanXoa} của khách hàng {tenKH}?",
                                     "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                lvTaiKhoan.Items.Remove(itemCanXoa);
                CapNhatSTT();
                TinhTongTien();

                txtSoTaiKhoan.Clear();
                txtTenKhachHang.Clear();
                txtDiaChi.Clear();
                txtSoTien.Clear();

                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lvTaiKhoan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvTaiKhoan.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lvTaiKhoan.SelectedItems[0];

                txtSoTaiKhoan.Text = selectedItem.SubItems[1].Text;
                txtTenKhachHang.Text = selectedItem.SubItems[2].Text;
                txtDiaChi.Text = selectedItem.SubItems[3].Text;
                txtSoTien.Text = selectedItem.SubItems[4].Text.Replace(" ", "").Replace(",", "").Replace(".", "");
            }
            else
            {
                txtTenKhachHang.Clear();
                txtDiaChi.Clear();
                txtSoTien.Clear();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}