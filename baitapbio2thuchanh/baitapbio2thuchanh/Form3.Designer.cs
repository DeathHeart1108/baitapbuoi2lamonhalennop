namespace baitapbio2thuchanh
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblThanhTien = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnChon = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // groupBox1 (vùng ghế)
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.groupBox1.Text = "MÀN HÌNH";
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Size = new System.Drawing.Size(500, 260);

            // lblThanhTien
            this.lblThanhTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblThanhTien.Location = new System.Drawing.Point(150, 300);
            this.lblThanhTien.Size = new System.Drawing.Size(200, 30);
            this.lblThanhTien.Text = "0";

            // label2
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label2.Location = new System.Drawing.Point(20, 300);
            this.label2.Size = new System.Drawing.Size(130, 30);
            this.label2.Text = "Thành tiền:";

            // btnChon
            this.btnChon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnChon.Location = new System.Drawing.Point(30, 350);
            this.btnChon.Size = new System.Drawing.Size(120, 40);
            this.btnChon.Text = "Chọn";

            // btnHuy
            this.btnHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnHuy.Location = new System.Drawing.Point(200, 350);
            this.btnHuy.Size = new System.Drawing.Size(120, 40);
            this.btnHuy.Text = "Hủy";

            // btnKetThuc
            this.btnKetThuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnKetThuc.Location = new System.Drawing.Point(370, 350);
            this.btnKetThuc.Size = new System.Drawing.Size(120, 40);
            this.btnKetThuc.Text = "Kết Thúc";

            // FormVe
            this.ClientSize = new System.Drawing.Size(550, 420);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblThanhTien);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnChon);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnKetThuc);
            this.Text = "Bán vé rạp chiếu phim";

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblThanhTien;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnChon;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnKetThuc;
    }
}
