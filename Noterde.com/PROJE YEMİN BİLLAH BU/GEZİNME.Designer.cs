namespace PROJE_YEMİN_BİLLAH_BU
{
    partial class GEZİNME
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
            listBox1 = new ListBox();
            pictureBox1 = new PictureBox();
            lblDetay = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(48, 12);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(466, 589);
            listBox1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(638, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(396, 293);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblDetay
            // 
            lblDetay.AutoSize = true;
            lblDetay.Location = new Point(809, 328);
            lblDetay.Name = "lblDetay";
            lblDetay.Size = new Size(38, 15);
            lblDetay.TabIndex = 2;
            lblDetay.Text = "label1";
            // 
            // GEZİNME
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1161, 620);
            Controls.Add(lblDetay);
            Controls.Add(pictureBox1);
            Controls.Add(listBox1);
            Name = "GEZİNME";
            Text = "GEZİNME";
            
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private PictureBox pictureBox1;
        private Label lblDetay;
    }
}