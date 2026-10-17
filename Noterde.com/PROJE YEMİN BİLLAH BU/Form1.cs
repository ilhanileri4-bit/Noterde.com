namespace PROJE_YEMİN_BİLLAH_BU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bu cihazda ilk defa girş yapıyorsunuz öncelikle lütfen kayıt olunuz.");
           
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Kayıt_ekranı kayıt = new Kayıt_ekranı();
            kayıt.ShowDialog();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.label4.Text = "User4006T";
            form3.ShowDialog();
            this.Hide();
            
            
            
            
            
        }
    }
}
