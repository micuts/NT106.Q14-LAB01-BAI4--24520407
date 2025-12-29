using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5_Lab1
{
    public partial class Form1 : Form
    {
        public String ten_phim { get; set; }
        Dictionary<string, double> GiaVe = new Dictionary<string, double>()
        {
            {"Đào, phở và piano",45000 },
            {"Mai",100000 },
            {"Gặp lại chị bầu",70000 },
            {"Tarot", 90000 }
        };
        List<string> Phim = new List<string>() { "Đào, phở và piano", "Mai", "Gặp lại chị bầu", "Tarot" };

        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(rap_phim_Load2);
        }
        private void Chon_Ghe(object sender, EventArgs e)
        {
            Form2 tnp = new Form2();

            Button btn = sender as Button;
            String loai = btn.Tag.ToString();
            double gia = GiaVe[ten_phim];
            if (loai == "Vot")
            {
                gia = gia * 0.25;
            }
            else if (loai == "Thuong")
            {
                gia *= 1;
            }
            else if (loai == "VIP")
            {
                gia *= 2;
            }
            textBox2.Text = gia.ToString();
        }
        private void rap_phim_Load2(object sender, EventArgs e)
        {
            A1.Tag = A5.Tag = B1.Tag = B5.Tag = C1.Tag = C5.Tag = "Vot";
            B2.Tag = B3.Tag = B4.Tag = "VIP";
            A2.Tag = A3.Tag = A4.Tag = C2.Tag = C3.Tag = C4.Tag = "Thuong";

            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                if (ctrl is Button && ctrl.Tag != null)
                {
                    if (ctrl is Button btn)
                    {
                        btn.Click += Chon_Ghe;
                    }
                }
            }

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thanh toán thành công!");

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
