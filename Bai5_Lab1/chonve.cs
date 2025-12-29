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
    public partial class Form2 : Form
    {
        Dictionary<string, List<string>> Rap_Phim = new Dictionary<string, List<string>>()
        {
            {"Đào, phở và piano",new List<string>{"1","2","3"} },
            {"Mai" ,new List<string> {"2","3"} },
            {"Gặp lại chị bầu",new List<string> {"1" } },
            {"Tarot" , new List<string> {"3"} }


        };
        List<string> Phim = new List<string>() { "Đào, phở và piano", "Mai", "Gặp lại chị bầu", "Tarot" };
        public Form2()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form2_Load);

        }
        private void Form2_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = Phim;
            comboBox1.SelectedItem = Phim[0];


        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Choose_Click(object sender, EventArgs e)
        {
           Form1 chonghe = new Form1();
    
         // PHẢI GÁN TRƯỚC KHI SHOW
            chonghe.ten_phim = comboBox1.SelectedItem.ToString(); 
    
             chonghe.ShowDialog();
          }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string rap = comboBox1.SelectedItem.ToString();
            comboBox2.DataSource = Rap_Phim[rap];
            comboBox2.SelectedItem = Rap_Phim[rap][0];
        }
    }
}
