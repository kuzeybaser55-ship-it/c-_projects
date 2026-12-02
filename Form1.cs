namespace DortIslem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // TextBox'lardaki metinleri sayıya çevirir.
        // Çeviri başarılıysa true döner, değilse uyarı verip false döner.
        private bool SayilariAl(out double sayi1, out double sayi2)
        {
            sayi2 = 0;
            if (!double.TryParse(txtSayi1.Text, out sayi1) ||
                !double.TryParse(txtSayi2.Text, out sayi2))
            {
                MessageBox.Show("Lütfen iki kutuya da geçerli bir sayı giriniz.", "Uyarı");
                return false;
            }
            return true;
        }

        private void btnTopla_Click(object sender, EventArgs e)
        {
            if (SayilariAl(out double s1, out double s2))
            {
                double sonuc = s1 + s2;
                lblSonuc.Text = "Sonuç: " + sonuc.ToString();
            }
        }

        private void btnCikar_Click(object sender, EventArgs e)
        {
            if (SayilariAl(out double s1, out double s2))
            {
                double sonuc = s1 - s2;
                lblSonuc.Text = "Sonuç: " + sonuc.ToString();
            }
        }

        private void btnCarp_Click(object sender, EventArgs e)
        {
            if (SayilariAl(out double s1, out double s2))
            {
                double sonuc = s1 * s2;
                lblSonuc.Text = "Sonuç: " + sonuc.ToString();
            }
        }

        private void btnBol_Click(object sender, EventArgs e)
        {
            if (SayilariAl(out double s1, out double s2))
            {
                if (s2 == 0)
                {
                    MessageBox.Show("Bir sayı sıfıra bölünemez!", "Hata");
                    return;
                }
                double sonuc = s1 / s2;
                lblSonuc.Text = "Sonuç: " + sonuc.ToString();
            }
        }
    }
}
