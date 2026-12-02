namespace DortIslem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSayi1 = new Label();
            lblSayi2 = new Label();
            txtSayi1 = new TextBox();
            txtSayi2 = new TextBox();
            btnTopla = new Button();
            btnCikar = new Button();
            btnCarp = new Button();
            btnBol = new Button();
            lblSonuc = new Label();
            SuspendLayout();
            //
            // lblSayi1
            //
            lblSayi1.AutoSize = true;
            lblSayi1.Location = new Point(30, 33);
            lblSayi1.Name = "lblSayi1";
            lblSayi1.Text = "1. Sayı:";
            //
            // txtSayi1
            //
            txtSayi1.Location = new Point(110, 30);
            txtSayi1.Name = "txtSayi1";
            txtSayi1.Size = new Size(200, 23);
            txtSayi1.TabIndex = 0;
            //
            // lblSayi2
            //
            lblSayi2.AutoSize = true;
            lblSayi2.Location = new Point(30, 73);
            lblSayi2.Name = "lblSayi2";
            lblSayi2.Text = "2. Sayı:";
            //
            // txtSayi2
            //
            txtSayi2.Location = new Point(110, 70);
            txtSayi2.Name = "txtSayi2";
            txtSayi2.Size = new Size(200, 23);
            txtSayi2.TabIndex = 1;
            //
            // btnTopla
            //
            btnTopla.Location = new Point(30, 115);
            btnTopla.Name = "btnTopla";
            btnTopla.Size = new Size(65, 35);
            btnTopla.TabIndex = 2;
            btnTopla.Text = "+";
            btnTopla.Click += btnTopla_Click;
            //
            // btnCikar
            //
            btnCikar.Location = new Point(105, 115);
            btnCikar.Name = "btnCikar";
            btnCikar.Size = new Size(65, 35);
            btnCikar.TabIndex = 3;
            btnCikar.Text = "-";
            btnCikar.Click += btnCikar_Click;
            //
            // btnCarp
            //
            btnCarp.Location = new Point(180, 115);
            btnCarp.Name = "btnCarp";
            btnCarp.Size = new Size(65, 35);
            btnCarp.TabIndex = 4;
            btnCarp.Text = "x";
            btnCarp.Click += btnCarp_Click;
            //
            // btnBol
            //
            btnBol.Location = new Point(255, 115);
            btnBol.Name = "btnBol";
            btnBol.Size = new Size(65, 35);
            btnBol.TabIndex = 5;
            btnBol.Text = "÷";
            btnBol.Click += btnBol_Click;
            //
            // lblSonuc
            //
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSonuc.Location = new Point(30, 170);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Text = "Sonuç: ";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 220);
            Controls.Add(lblSayi1);
            Controls.Add(txtSayi1);
            Controls.Add(lblSayi2);
            Controls.Add(txtSayi2);
            Controls.Add(btnTopla);
            Controls.Add(btnCikar);
            Controls.Add(btnCarp);
            Controls.Add(btnBol);
            Controls.Add(lblSonuc);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dört İşlem Hesap Makinesi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSayi1;
        private Label lblSayi2;
        private TextBox txtSayi1;
        private TextBox txtSayi2;
        private Button btnTopla;
        private Button btnCikar;
        private Button btnCarp;
        private Button btnBol;
        private Label lblSonuc;
    }
}
