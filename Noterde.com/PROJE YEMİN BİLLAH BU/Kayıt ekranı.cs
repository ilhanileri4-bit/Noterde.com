using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJE_YEMİN_BİLLAH_BU
{
    public partial class Kayıt_ekranı : Form
    {
        public Kayıt_ekranı()
        {
            InitializeComponent();
        }
        
        public static string ad;
        public static string  sifre;







        bool SifreGecerliMi(string sifre)
        {
            string pattern = @"^(?=.*\p{Ll})(?=.*\p{Lu})(?=.*\d)(?=.*[\W_]).{8,}$";

            return Regex.IsMatch(sifre, pattern);

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        
           
        private void button2_Click(object sender, EventArgs e)
        {
           


        }

        private void button3_Click(object sender, EventArgs e)
        {
              ad = textBox1.Text;
              sifre = textBox2.Text;

           
            bool varMi = Veri.Kullanicilar.Any(k => k.KullaniciAdi == ad);

            if (varMi)
            {
                MessageBox.Show("Bu kullanıcı adı zaten kayıtlı ❌");
                return;
            }

            Kullanici yeni = new Kullanici()
            {
                KullaniciAdi = ad,
                Sifre = sifre
            };

            Veri.Kullanicilar.Add(yeni);

            MessageBox.Show("Kayıt başarılı 👍");
            Form2 f2 = new Form2(this);
            f2.ShowDialog();
            this.Hide();
            

        }
    }
    }

