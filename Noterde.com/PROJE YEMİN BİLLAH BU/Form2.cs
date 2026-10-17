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
    public partial class Form2 : Form
    {
        public Form2(Form1 form1)
        {
        }

        public Form2(Kayıt_ekranı kayıt_ekranı)
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Kayıt_ekranı.ad == textBox1.Text&&Kayıt_ekranı.sifre==textBox2.Text)
            {
                MessageBox.Show("giriş başarılı");
                Form3 form3 = new Form3();
                form3.label4.Text=textBox1.Text;
                form3.ShowDialog();
                this.Hide();
                
            }
            else
            {
                MessageBox.Show("giriş başarısız");
            }
           
            



        }
    }
}
