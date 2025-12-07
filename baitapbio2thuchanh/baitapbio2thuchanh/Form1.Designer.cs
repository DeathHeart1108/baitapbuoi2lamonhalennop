namespace baitapbio2thuchanh
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Label9 = new System.Windows.Forms.Label();
            this.colDTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvSV = new System.Windows.Forms.DataGridView();
            this.colKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cboKhoaLoc = new System.Windows.Forms.ComboBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.label = new System.Windows.Forms.Label();
            this.txtTongNu = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.txtTongNam = new System.Windows.Forms.TextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.btnThemSua = new System.Windows.Forms.Button();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.txtDTB = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtMSSV = new System.Windows.Forms.TextBox();
            this.chkNu = new System.Windows.Forms.CheckBox();
            this.chkNam = new System.Windows.Forms.CheckBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.btnXoa = new System.Windows.Forms.Button();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.chkDarkMode = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSV)).BeginInit();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Label9
            // 
            this.Label9.AutoSize = true;
            this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Label9.ForeColor = System.Drawing.SystemColors.Desktop;
            this.Label9.Location = new System.Drawing.Point(230, 9);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(332, 31);
            this.Label9.TabIndex = 25;
            this.Label9.Text = "Quản lý thông tin sinh viên";
            // 
            // colDTB
            // 
            this.colDTB.HeaderText = "ĐTB";
            this.colDTB.Name = "colDTB";
            // 
            // colGioiTinh
            // 
            this.colGioiTinh.HeaderText = "Giới Tính";
            this.colGioiTinh.Name = "colGioiTinh";
            // 
            // colHoTen
            // 
            this.colHoTen.HeaderText = "Họ Tên";
            this.colHoTen.Name = "colHoTen";
            // 
            // colMSSV
            // 
            this.colMSSV.HeaderText = "MSSV";
            this.colMSSV.Name = "colMSSV";
            // 
            // dgvSV
            // 
            this.dgvSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMSSV,
            this.colHoTen,
            this.colGioiTinh,
            this.colDTB,
            this.colKhoa});
            this.dgvSV.Location = new System.Drawing.Point(337, 125);
            this.dgvSV.Name = "dgvSV";
            this.dgvSV.Size = new System.Drawing.Size(546, 302);
            this.dgvSV.TabIndex = 24;
            // 
            // colKhoa
            // 
            this.colKhoa.HeaderText = "Khoa";
            this.colKhoa.Name = "colKhoa";
            // 
            // cboKhoaLoc
            // 
            this.cboKhoaLoc.FormattingEnabled = true;
            this.cboKhoaLoc.Location = new System.Drawing.Point(523, 78);
            this.cboKhoaLoc.Name = "cboKhoaLoc";
            this.cboKhoaLoc.Size = new System.Drawing.Size(121, 21);
            this.cboKhoaLoc.TabIndex = 23;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(698, 81);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(100, 20);
            this.txtTimKiem.TabIndex = 22;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(808, 79);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(75, 23);
            this.btnTimKiem.TabIndex = 21;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label.Location = new System.Drawing.Point(467, 79);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(41, 17);
            this.label.TabIndex = 20;
            this.label.Text = "Khoa";
            // 
            // txtTongNu
            // 
            this.txtTongNu.Location = new System.Drawing.Point(761, 447);
            this.txtTongNu.Name = "txtTongNu";
            this.txtTongNu.Size = new System.Drawing.Size(100, 20);
            this.txtTongNu.TabIndex = 19;
            this.txtTongNu.Text = "0";
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label7.Location = new System.Drawing.Point(692, 448);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(63, 17);
            this.Label7.TabIndex = 18;
            this.Label7.Text = "Tổng Nữ";
            // 
            // txtTongNam
            // 
            this.txtTongNam.Location = new System.Drawing.Point(544, 447);
            this.txtTongNam.Name = "txtTongNam";
            this.txtTongNam.Size = new System.Drawing.Size(100, 20);
            this.txtTongNam.TabIndex = 17;
            this.txtTongNam.Text = "0";
            // 
            // Label6
            // 
            this.Label6.AutoSize = true;
            this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label6.Location = new System.Drawing.Point(464, 448);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(74, 17);
            this.Label6.TabIndex = 16;
            this.Label6.Text = "Tổng Nam";
            // 
            // btnThemSua
            // 
            this.btnThemSua.Location = new System.Drawing.Point(6, 437);
            this.btnThemSua.Name = "btnThemSua";
            this.btnThemSua.Size = new System.Drawing.Size(93, 39);
            this.btnThemSua.TabIndex = 14;
            this.btnThemSua.Text = "Thêm/Sửa";
            this.btnThemSua.UseVisualStyleBackColor = true;
            // 
            // cboKhoa
            // 
            this.cboKhoa.FormattingEnabled = true;
            this.cboKhoa.Location = new System.Drawing.Point(114, 301);
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Size = new System.Drawing.Size(190, 21);
            this.cboKhoa.TabIndex = 10;
            // 
            // txtDTB
            // 
            this.txtDTB.Location = new System.Drawing.Point(114, 237);
            this.txtDTB.Name = "txtDTB";
            this.txtDTB.Size = new System.Drawing.Size(156, 20);
            this.txtDTB.TabIndex = 9;
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(114, 119);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(190, 20);
            this.txtHoTen.TabIndex = 8;
            // 
            // txtMSSV
            // 
            this.txtMSSV.Location = new System.Drawing.Point(114, 55);
            this.txtMSSV.Name = "txtMSSV";
            this.txtMSSV.Size = new System.Drawing.Size(190, 20);
            this.txtMSSV.TabIndex = 7;
            // 
            // chkNu
            // 
            this.chkNu.AutoSize = true;
            this.chkNu.Location = new System.Drawing.Point(230, 177);
            this.chkNu.Name = "chkNu";
            this.chkNu.Size = new System.Drawing.Size(40, 17);
            this.chkNu.TabIndex = 6;
            this.chkNu.Text = "Nữ";
            this.chkNu.UseVisualStyleBackColor = true;
            // 
            // chkNam
            // 
            this.chkNam.AutoSize = true;
            this.chkNam.Location = new System.Drawing.Point(114, 176);
            this.chkNam.Name = "chkNam";
            this.chkNam.Size = new System.Drawing.Size(48, 17);
            this.chkNam.TabIndex = 5;
            this.chkNam.Text = "Nam";
            this.chkNam.UseVisualStyleBackColor = true;
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label5.Location = new System.Drawing.Point(6, 301);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(100, 17);
            this.Label5.TabIndex = 4;
            this.Label5.Text = "Chuyên ngành";
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label4.Location = new System.Drawing.Point(6, 238);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(108, 17);
            this.Label4.TabIndex = 3;
            this.Label4.Text = "Điểm trung bình";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label3.Location = new System.Drawing.Point(6, 178);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(60, 17);
            this.Label3.TabIndex = 2;
            this.Label3.Text = "Giới tính";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label2.Location = new System.Drawing.Point(6, 120);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(50, 17);
            this.Label2.TabIndex = 1;
            this.Label2.Text = "Họ tên";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Label1.Location = new System.Drawing.Point(6, 56);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(87, 17);
            this.Label1.TabIndex = 0;
            this.Label1.Text = "Mã sinh viên";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(223, 437);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(93, 39);
            this.btnXoa.TabIndex = 15;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.cboKhoa);
            this.GroupBox1.Controls.Add(this.txtDTB);
            this.GroupBox1.Controls.Add(this.txtHoTen);
            this.GroupBox1.Controls.Add(this.txtMSSV);
            this.GroupBox1.Controls.Add(this.chkNu);
            this.GroupBox1.Controls.Add(this.chkNam);
            this.GroupBox1.Controls.Add(this.Label5);
            this.GroupBox1.Controls.Add(this.Label4);
            this.GroupBox1.Controls.Add(this.Label3);
            this.GroupBox1.Controls.Add(this.Label2);
            this.GroupBox1.Controls.Add(this.Label1);
            this.GroupBox1.Location = new System.Drawing.Point(6, 79);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(310, 348);
            this.GroupBox1.TabIndex = 13;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "Thông tin sinh viên";
            // 
            // chkDarkMode
            // 
            this.chkDarkMode.AutoSize = true;
            this.chkDarkMode.Location = new System.Drawing.Point(682, 22);
            this.chkDarkMode.Name = "chkDarkMode";
            this.chkDarkMode.Size = new System.Drawing.Size(75, 17);
            this.chkDarkMode.TabIndex = 26;
            this.chkDarkMode.Text = "Chế độ tối";
            this.chkDarkMode.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(893, 507);
            this.Controls.Add(this.chkDarkMode);
            this.Controls.Add(this.Label9);
            this.Controls.Add(this.dgvSV);
            this.Controls.Add(this.cboKhoaLoc);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.label);
            this.Controls.Add(this.txtTongNu);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.txtTongNam);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.btnThemSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.GroupBox1);
            this.Name = "Form1";
            this.Text = "Quản lý sinh viên";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSV)).EndInit();
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.DataGridViewTextBoxColumn colDTB;
        internal System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        internal System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        internal System.Windows.Forms.DataGridViewTextBoxColumn colMSSV;
        internal System.Windows.Forms.DataGridView dgvSV;
        internal System.Windows.Forms.DataGridViewTextBoxColumn colKhoa;
        internal System.Windows.Forms.ComboBox cboKhoaLoc;
        internal System.Windows.Forms.TextBox txtTimKiem;
        internal System.Windows.Forms.Button btnTimKiem;
        internal System.Windows.Forms.Label label;
        internal System.Windows.Forms.TextBox txtTongNu;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.TextBox txtTongNam;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Button btnThemSua;
        internal System.Windows.Forms.ComboBox cboKhoa;
        internal System.Windows.Forms.TextBox txtDTB;
        internal System.Windows.Forms.TextBox txtHoTen;
        internal System.Windows.Forms.TextBox txtMSSV;
        internal System.Windows.Forms.CheckBox chkNu;
        internal System.Windows.Forms.CheckBox chkNam;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button btnXoa;
        internal System.Windows.Forms.GroupBox GroupBox1;
        private System.Windows.Forms.CheckBox chkDarkMode;
    }
}
