using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJE_YEMİN_BİLLAH_BU
{
    public partial class İlanEkleme : Form
    {
        public İlanEkleme()
        {
            InitializeComponent();
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resimler|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = ofd.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            İnceleme inceleme = new İnceleme();
                       
            inceleme.textBox1.Text = comboBox1.Text;
            inceleme.richTextBox1.Text= textBox2.Text;
            inceleme.textBox3.Text= textBox5.Text;
            inceleme.textBox2.Text = textBox4.Text;
            inceleme.textBox4.Text = textBox3.Text;
            inceleme.İlanBaşlığı.Text = textBox1.Text;
            inceleme.pictureBox1.ImageLocation = pictureBox1.ImageLocation;
            
            
            inceleme.ShowDialog();
            this.Hide();





        }
    }
}
