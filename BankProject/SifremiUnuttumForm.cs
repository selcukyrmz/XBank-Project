// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

// X Bank - Copyright(c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using xbank.dll;

namespace BankProject
{
    public partial class SifremiUnuttumForm : Form
    {
        Atmİslem atm;
        bool islemde = false; // art arda tıklamayı engeller

        // Hata mesajı fonksiyonu -> Hata(parameter)
        private void Hata(string mesaj)
        {
            MessageBox.Show("X Bank: " + mesaj, "X Bank Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Başarılı işlem mesajı -> Bilgi(parameter)
        private void Bilgi(string mesaj)
        {
            MessageBox.Show("X Bank: " + mesaj, "X Bank Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Açılışta TextBox-Label-Form ayarlamaları için -> Kontrol() fonksiyonu
        private void Kontrol()
        {
            // ------- TextBox ------- //
            txtTC.BackColor = Color.FromArgb(250, 247, 240);
            txtAdSoyad.BackColor = Color.FromArgb(250, 247, 240);
            txtYeniSifre.BackColor = Color.FromArgb(250, 247, 240);
            txtYeniSifreTekrar.BackColor = Color.FromArgb(250, 247, 240);
            txtTC.MaxLength = 11;
            txtAdSoyad.MaxLength = 100;
            txtYeniSifre.MaxLength = 64;
            txtYeniSifreTekrar.MaxLength = 64;
            txtYeniSifre.UseSystemPasswordChar = false;
            txtYeniSifreTekrar.UseSystemPasswordChar = false;
            txtYeniSifre.PasswordChar = '*';
            txtYeniSifreTekrar.PasswordChar = '*';
            txtTC.Focus();
            // ------- TextBox ------- //

            // ------- Label ------- //
            lblSifremiUnuttumBaslik.ForeColor = Color.FromArgb(11, 31, 63);
            lblSifremiUnuttumBaslikAciklama.ForeColor = Color.FromArgb(74, 85, 104);
            lblTC.ForeColor = Color.FromArgb(11, 31, 63);
            lblAdSoyad.ForeColor = Color.FromArgb(11, 31, 63);
            lblYeniSifre.ForeColor = Color.FromArgb(11, 31, 63);
            lblYeniSifreTekrar.ForeColor = Color.FromArgb(11, 31, 63);
            lblSifreyiSifirla.ForeColor = Color.FromArgb(255, 255, 255);
            lblGirisEkraninaDon.ForeColor = Color.FromArgb(11, 31, 63);
            // ------- Label ------- //

            // ------- Form ------- //
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            // ------- Form ------- //

            pictGoz.Hide();
            pictGoz2.Hide();
        }

        // Şifre yenile fonksiyonu -> SifreYenile()
        private void SifreYenile()
        {
            if (islemde) return;

            string tc = txtTC.Text.Trim();
            string adSoyad = txtAdSoyad.Text.Trim();
            string sifre = txtYeniSifre.Text;
            string tekrar = txtYeniSifreTekrar.Text;

            if (tc == "" || adSoyad == "" || sifre == "" || tekrar == "")
            {
                Hata("Lütfen tüm alanları doldurunuz.");
                return;
            }

            if (!tc.All(char.IsDigit) || tc.Length != 11)
            {
                Hata("TC Kimlik Numarası 11 haneli ve sadece rakam olmalıdır.");
                return;
            }

            if (sifre != tekrar)
            {
                Hata("Girilen şifreler birbiriyle aynı değil.");
                txtYeniSifreTekrar.Clear();
                txtYeniSifreTekrar.Focus();
                return;
            }

            islemde = true;
            bool basarili = false;
            string hataMesaji = "";

            try
            {
                basarili = atm.SifreYenile(tc, adSoyad, sifre);
                hataMesaji = atm.SonHata;
            }
            catch (Exception)
            {
                basarili = false;
                hataMesaji = "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.";
            }
            finally
            {
                // şifreler ekranda ve bellekte kalmasın
                txtYeniSifre.Clear();
                txtYeniSifreTekrar.Clear();
                islemde = false;
            }

            if (basarili)
            {
                Bilgi("Şifreniz yenilendi. Yeni şifrenizle giriş yapabilirsiniz.");
            }
            else
            {
                Hata(hataMesaji);
                txtYeniSifre.Focus();
            }
        }

        // Şifreyi göster / gizle
        private void SifreGosterGizle2()
        {
            if (txtYeniSifreTekrar.PasswordChar != '\0')
            {
                txtYeniSifreTekrar.PasswordChar = '\0';
                pictGizliGoz2.Hide();
                pictGoz2.Show();
            }

            else
            {
                txtYeniSifreTekrar.PasswordChar = '*';
                pictGoz2.Hide();
                pictGizliGoz2.Show();
            }
        }
        private void SifreGosterGizle()
        {
            if (txtYeniSifre.PasswordChar != '\0')
            {
                txtYeniSifre.PasswordChar = '\0';
                pictGizliGoz.Hide();
                pictGoz.Show();
            }

            else
            {
                txtYeniSifre.PasswordChar = '*';
                pictGoz.Hide();
                pictGizliGoz.Show();
            }
        }

        public SifremiUnuttumForm()
        {
            InitializeComponent();
            atm = new Atmİslem();

        }

        private void SifremiUnuttumForm_Load(object sender, EventArgs e)
        {
            Kontrol();
        }

        // 'Türkiye Cumhuriyeti' Kimlik Numarası kutusuna sadece rakam
        private void txtTC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void lblSifreyiSifirla_Click(object sender, EventArgs e)
        {
            SifreYenile();
        }

        private void lblGirisEkraninaDon_Click(object sender, EventArgs e)
        {
            GirisForm giris = new GirisForm();
            giris.ShowDialog();
            this.Close();
        }

        private void pictGizliGoz_Click(object sender, EventArgs e)
        {
            SifreGosterGizle();
        }

        private void pictGizliGoz2_Click(object sender, EventArgs e)
        {
            SifreGosterGizle2();
        }

        private void pictGoz2_Click(object sender, EventArgs e)
        {
            SifreGosterGizle2();
        }

        private void pictGoz_Click(object sender, EventArgs e)
        {
            SifreGosterGizle();
        }
    }
}
