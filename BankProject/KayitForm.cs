// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Drawing;
using System.Windows.Forms;
using xbank.dll;
namespace BankProject
{
    public partial class KayitForm : Form
    {
        Hesaplar h;
        Musteriler m;
        Atmİslem atm;
        bool islemVar = false;

        public KayitForm()
        {
            InitializeComponent();

            // Class başlatması
            atm = new Atmİslem();
            h = new Hesaplar();
            m = h._hesapSahibi;
        }

        private void KayitForm_Load(object sender, EventArgs e)
        {
            Kontrol();
        }

        // Hata mesajı fonksiyonu -> Hata(parameter)
        private void Hata(string mesaj)
        {
            MessageBox.Show("X Bank: " + mesaj, "X Bank Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Şifre gizle/göster
        private void SifreGosterGizle()
        {
            if (txtSifre.PasswordChar != '\0')
            {
                txtSifre.PasswordChar = '\0';
                pictGizliGoz.Hide();
                pictGoz.Show();
            }
            else
            {
                txtSifre.PasswordChar = '*';
                pictGoz.Hide();
                pictGizliGoz.Show();
            }
        }

        // Kayıt olma fonksiyonu -> KayitOl()
        private void KayitOl()
        {
            if (islemVar) return;
            islemVar = true;

            try
            {
                string adSoyad = txtAdSoyad.Text.Trim();
                string tc = txtTC.Text.Trim();
                string sifre = txtSifre.Text;

                // Fazla boşlukları sil
                while (adSoyad.Contains("  "))
                {
                    adSoyad = adSoyad.Replace("  ", " ");
                }

                // Boş alan kontrolü
                if (string.IsNullOrEmpty(adSoyad) || string.IsNullOrEmpty(tc) || string.IsNullOrEmpty(sifre))
                {
                    Hata("Lütfen tüm alanları doldurunuz.");
                    return;
                }

                // Ad-soyad kontrolü //
                if (adSoyad.Length < 3 || adSoyad.Length > 100)
                {
                    Hata("Ad Soyad 3 ile 100 karakter arasında olmalıdır.");
                    return;
                }

                foreach (char c in adSoyad)
                {
                    if (!char.IsLetter(c) && c != ' ')
                    {
                        Hata("Lütfen sadece harflerden oluşan Adınızı Soyadınızı Giriniz.");
                        return;
                    }
                }

                if (!adSoyad.Contains(" "))
                {
                    Hata("Lütfen adınızı ve soyadınızı birlikte giriniz.");
                    return;
                }
                // Ad-soyad kontrolü //

                // 'Türkiye Cumhuriyeti' Kimlik Numarası kontrolü
                if (tc.Length != 11)
                {
                    Hata("TC Kimlik Numarası 11 haneli olmalıdır.");
                    return;
                }

                foreach (char c in tc)
                {
                    if (c < '0' || c > '9')
                    {
                        Hata("Lütfen sadece rakamlardan oluşan TC Kimlik Numaranızı Giriniz.");
                        return;
                    }
                }
                // 'Türkiye Cumhuriyeti' Kimlik Numarası kontrolü

                // 'Türkiye Cumhuriyeti' Kimlik Numarası algoritması
                int[] d = new int[11];
                for (int i = 0; i < 11; i++)
                {
                    d[i] = tc[i] - '0';
                }

                int tekler = d[0] + d[2] + d[4] + d[6] + d[8];
                int ciftler = d[1] + d[3] + d[5] + d[7];
                int onuncu = ((tekler * 7 - ciftler) % 10 + 10) % 10;

                int toplam = 0;
                for (int i = 0; i < 10; i++)
                {
                    toplam += d[i];
                }

                if (d[0] == 0 || d[9] != onuncu || d[10] != toplam % 10)
                {
                    Hata("Geçersiz TC Kimlik Numarası.");
                    return;
                }

                // Şifre kontrolü //
                if (sifre.Length < 8 || sifre.Length > 64)
                {
                    Hata("Şifre 8 ile 64 karakter arasında olmalıdır.");
                    return;
                }

                bool buyuk = false;
                bool kucuk = false;
                bool rakam = false;
                bool bosluk = false;

                foreach (char c in sifre)
                {
                    if (char.IsUpper(c)) buyuk = true;
                    if (char.IsLower(c)) kucuk = true;
                    if (char.IsDigit(c)) rakam = true;
                    if (char.IsWhiteSpace(c)) bosluk = true;
                }

                if (bosluk)
                {
                    Hata("Şifre boşluk içeremez.");
                    return;
                }

                if (!buyuk || !kucuk || !rakam)
                {
                    Hata("Şifre en az bir büyük harf, bir küçük harf ve bir rakam içermelidir.");
                    return;
                }
                // Şifre kontrolü //


                // Kayıt işlemi
                m.Yukle(0, tc, adSoyad, sifre);

                if (atm.KayitOl(h, sifre))
                {
                    MessageBox.Show("Hesabınız Oluşturuldu, Bilgileriniz:\n Adınız Soyadınız: " + m._adsoyad + "\n Hesap No: " + h._hesapNo + "\n IBAN: " + h._IBAN);
                    this.Close();
                }

                else
                {
                    Hata(atm.SonHata != "" ? atm.SonHata : "Kayıt yapılamadı. Bilgilerinizi kontrol edip tekrar deneyiniz.");
                }

            }

            catch (Exception)
            {
                Hata("Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.");
            }

            finally
            {
                txtSifre.Clear();
                islemVar = false;
            }
            // Kayıt işlemi

        }

        // Label-TextBox-Form ayarlamaları için -> Kontrol() fonksiyonu
        private void Kontrol()
        {
            // ------- Label -------
            lblHesapOlustur.ForeColor = Color.FromArgb(255, 255, 255);
            lblHesapOlusturBaslikAciklama.ForeColor = Color.FromArgb(74, 85, 104);
            lblSifre.ForeColor = Color.FromArgb(11, 33, 63);
            lblTC.ForeColor = Color.FromArgb(11, 33, 63);
            lblGirisEkran.ForeColor = Color.FromArgb(11, 33, 63);
            lblAdSoyad.ForeColor = Color.FromArgb(11, 33, 63);
            lblHesapOlusturBaslik.ForeColor = Color.FromArgb(11, 33, 63);
            // ------- Label -------

            // ------- TextBox -------
            txtSifre.BackColor = Color.FromArgb(250, 247, 240);
            txtTC.BackColor = Color.FromArgb(250, 247, 240);
            txtTC.MaxLength = 11;
            txtTC.Focus();
            txtSifre.UseSystemPasswordChar = false;
            txtAdSoyad.BackColor = Color.FromArgb(250, 247, 240);
            txtAdSoyad.MaxLength = 100;
            txtSifre.MaxLength = 64;
            txtSifre.PasswordChar = '*';
            // ------- TextBox -------

            // ------- Form ------- //
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            // ------- Form ------- //

        }

        private void lblHesapOlustur2_Click(object sender, EventArgs e)
        {
            KayitOl();
        }

        private void lblGirisEkran_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void txtTC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }

        private void pictGoz_Click(object sender, EventArgs e)
        {
            SifreGosterGizle();
        }

        private void pictGizliGoz_Click(object sender, EventArgs e)
        {
            SifreGosterGizle();
        }
    }
}