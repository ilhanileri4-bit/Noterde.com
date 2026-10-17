namespace PROJE_YEMİN_BİLLAH_BU
{
    partial class Kayıt_ekranı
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
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            button3 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Red;
            textBox1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textBox1.ForeColor = Color.Yellow;
            textBox1.Location = new Point(488, 167);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(315, 43);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.OliveDrab;
            label1.Location = new Point(88, 173);
            label1.Name = "label1";
            label1.Size = new Size(268, 37);
            label1.TabIndex = 1;
            label1.Text = "Kullanıcı Adı Giriniz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI", 27.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(136, 9);
            label2.Name = "label2";
            label2.Size = new Size(855, 50);
            label2.TabIndex = 2;
            label2.Text = "Aşağıda İstenen bilgileri girerek kayıt olabilirsiniz";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.ForeColor = Color.OliveDrab;
            label3.Location = new Point(88, 313);
            label3.Name = "label3";
            label3.Size = new Size(245, 37);
            label3.TabIndex = 3;
            label3.Text = "Şifre Oluşturunuz.";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Red;
            textBox2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textBox2.ForeColor = Color.Yellow;
            textBox2.Location = new Point(488, 310);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(315, 43);
            textBox2.TabIndex = 4;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 192, 255);
            button3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.Location = new Point(488, 457);
            button3.Name = "button3";
            button3.Size = new Size(315, 54);
            button3.TabIndex = 7;
            button3.Text = "Kontrol Et";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Kayıt_ekranı
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1266, 612);
            Controls.Add(button3);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            ForeColor = SystemColors.ButtonFace;
            Name = "Kayıt_ekranı";
            Text = "Kayıt_ekranı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox2;
        private Button button3;
    }
}