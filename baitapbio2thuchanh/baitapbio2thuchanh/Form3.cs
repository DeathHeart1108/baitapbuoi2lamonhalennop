using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace baitapbio2thuchanh
{
    public partial class Form3 : Form
    {
        List<Button> selectedSeats = new List<Button>();

        Dictionary<int, int> priceTable = new Dictionary<int, int>()
        {
            { 1,30000 },{ 2,30000 },{ 3,30000 },{ 4,30000 },{ 5,30000 },
            { 6,40000 },{ 7,40000 },{ 8,40000 },{ 9,40000 },{ 10,40000 },
            { 11,50000 },{ 12,50000 },{ 13,50000 },{ 14,50000 },{ 15,50000 },
            { 16,80000 },{ 17,80000 },{ 18,80000 },{ 19,80000 },{ 20,80000 }
        };

        public Form3()
        {
            InitializeComponent();

            // Tạo 20 ghế tự động
            CreateSeats();

            // Gán sự kiện theo style Form2
            btnChon.Click += BtnChon_Click;
            btnHuy.Click += BtnHuy_Click;
            btnKetThuc.Click += BtnKetThuc_Click;
        }

        private void CreateSeats()
        {
            int n = 1;
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Button seat = new Button();
                    seat.Text = n.ToString();
                    seat.Width = 70;
                    seat.Height = 40;
                    seat.BackColor = Color.White;

                    seat.Left = 20 + col * 85;
                    seat.Top = 30 + row * 50;

                    seat.Click += Seat_Click;

                    groupBox1.Controls.Add(seat);
                    n++;
                }
            }
        }

        private void Seat_Click(object sender, EventArgs e)
        {
            Button seat = sender as Button;

            if (seat.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seat.BackColor == Color.White)
            {
                seat.BackColor = Color.Blue;
                selectedSeats.Add(seat);
            }
            else if (seat.BackColor == Color.Blue)
            {
                seat.BackColor = Color.White;
                selectedSeats.Remove(seat);
            }

            UpdateTotal();
        }

        private void BtnChon_Click(object sender, EventArgs e)
        {
            foreach (var seat in selectedSeats)
            {
                seat.BackColor = Color.Yellow;
            }

            selectedSeats.Clear();
            UpdateTotal();
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            foreach (var seat in selectedSeats)
            {
                seat.BackColor = Color.White;
            }

            selectedSeats.Clear();
            UpdateTotal();
        }

        private void BtnKetThuc_Click(object sender, EventArgs e)
        {
            var ans = MessageBox.Show("Bạn chắc chắn muốn thoát?",
                "Thoát chương trình", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ans == DialogResult.Yes)
                this.Close();
        }

        private void UpdateTotal()
        {
            int total = 0;

            foreach (var seat in selectedSeats)
            {
                int seatNumber = int.Parse(seat.Text);
                total += priceTable[seatNumber];
            }

            lblThanhTien.Text = total.ToString();
        }
    }
}
