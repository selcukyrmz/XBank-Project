// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using xbank.dll;
namespace BankProject
{
    public partial class GirisForm : Form
    {
        Atmİslem atm;
        int hataSayisi = 0; // yanlış giriş sayacı

        // Hata mesajı fonksiyonu -> Hata(parameter)
        private void Hata(string mesaj)
        {
            MessageBox.Show("X Bank: " + mesaj, "X Bank Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Giriş yap fonksiyonu -> GirisYap()
        private void GirisYap()
        {
            try
            {
                string tc = txtTC.Text.Trim();
                string sifre = txtSifre.Text;

                if (tc == "" || sifre == "")
                {
                    Hata("Lütfen Şifrenizi ve TC Kimlik Numaranızı Giriniz.");
                    return;
                }

                if (!tc.All(char.IsDigit) || tc.Length != 11)
                {
                    Hata("TC Kimlik Numarası 11 haneli ve sadece rakam olmalıdır.");
                    return;
                }

                if (atm.GirisYap(tc, sifre))
                {
                    hataSayisi = 0;
                    MessageBox.Show("Hoşgeldiniz, Sayın " + Hesaplar.Oturum.Aktif._hesapSahibi._adsoyad + ".", "X Bank Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtTC.Clear();
                    txtSifre.Clear();
                    this.Hide();

                    using (AnaPanelForm anapanel = new AnaPanelForm())
                    {
                        anapanel.ShowDialog();
                    }

                    // panel kapat-oturum kapat
                    Hesaplar.Oturum.Kapat();
                    txtTC.Focus();
                    this.Show();
                }
                else
                {
                    // veritabanı hatası sonucu gösterilecek
                    if (atm.SonHata != "")
                    {
                        Hata(atm.SonHata);
                        return;
                    }

                    hataSayisi++;
                    txtSifre.Clear();

                    if (hataSayisi >= 3)
                    {
                        MessageBox.Show("X Bank: 3 kez hatalı giriş yaptınız. Güvenliğiniz için kartınız iade ediliyor.", "X Bank Güvenlik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                        return;
                    }

                    Hata("Hesabınız Bulunamadı. Lütfen Şifrenizi ve TC Kimlik Numaranızı Kontrol Ediniz. Kalan hakkınız: " + (3 - hataSayisi));
                }
            }
            catch (Exception)
            {
                Hata("Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.");
                this.Show();
            }
        }
        
        // Açılışta Label-TextBox-PictureBox-Form ayarlamaları için -> Kontrol() fonksiyonu
        private void Kontrol()
        {
            // ------- Label ------- //
            lblGirisYapBaslik.ForeColor = Color.FromArgb(11, 33, 63);
            lblGirisYapBaslikAciklama.ForeColor = Color.FromArgb(74, 85, 104);
            lblTC.ForeColor = Color.FromArgb(11, 33, 63);
            lblHesapOlustur.ForeColor = Color.FromArgb(11, 33, 63);
            lblSifre.ForeColor = Color.FromArgb(11, 33, 63);
            lblCikis.ForeColor = Color.FromArgb(11, 33, 63);
            lblSifreUnut.ForeColor = Color.FromArgb(11, 33, 63);
            // ------- Label ------- //

            // ------- TextBox ------- //
            txtSifre.BackColor = Color.FromArgb(250, 247, 240);
            txtTC.BackColor = Color.FromArgb(250, 247, 240);
            txtTC.MaxLength = 11;
            txtSifre.MaxLength = 64;
            txtTC.Focus();
            txtSifre.PasswordChar = '*';
            // ------- TextBox ------- //

            // ------- PictureBox ------- //
            pictGoz.Hide();
            // ------- PictureBox ------- //

            // ------- Form ------- //
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            // ------- Form ------- //
        }

        // Şifreyi göster / gizle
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

        public GirisForm()
        {
            InitializeComponent();
            atm = new Atmİslem();
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {
            Kontrol();
        }

        private void pictGoz_Click(object sender, EventArgs e)
        {
            SifreGosterGizle();
        }

        private void pictGizliGoz_Click(object sender, EventArgs e)
        {
            SifreGosterGizle();
        }

        private void lblGirisYap2_Click(object sender, EventArgs e)
        {
            GirisYap();
        }

        private void pictLogin_Click(object sender, EventArgs e)
        {
            GirisYap();
        }

        private void lblHesapOlustur_Click(object sender, EventArgs e)
        {
            using (KayitForm k = new KayitForm())
            {
                k.ShowDialog();
            }
        }

        private void lblCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblSifreUnut_Click(object sender, EventArgs e)
        {
            SifremiUnuttumForm sifre = new SifremiUnuttumForm();
            sifre.ShowDialog();
            this.Close();
        }
    }
}
