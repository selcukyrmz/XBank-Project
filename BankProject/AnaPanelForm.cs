// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Windows.Forms;
using xbank.dll;

namespace BankProject
{
    public partial class AnaPanelForm : Form
    {
        Musteriler m;
        Hesaplar h;
        Atmİslem atm;

        // 5 saniye bekleme için -> Timer
        Timer bekleme;
        bool bekliyor = false;
        string sonrakiIslem = "";

        // Hata mesajı fonksiyonu -> Hata(parameter)
        private void Hata(string mesaj)
        {
            MessageBox.Show("X Bank: " + mesaj, "X Bank Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Bilgi mesajı fonksiyonu -> Bilgi(parameter)
        private void Bilgi(string mesaj)
        {
            MessageBox.Show("X Bank: " + mesaj, "X Bank", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Bakiye yazma fonksiyonu -> BakiyeYaz() - "N2" -> renk belirlemesi içindir
        private void BakiyeYaz()
        {
            lblBakiye.Text = h._bakiye.ToString("N2") + " TL";
        }


        // Tutar kutusunu okur (Örnek: 250 veya 250,50)
        private bool TutarOku(out decimal tutar)
        {
            if (!decimal.TryParse(txtİslemTutar.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out tutar) || tutar <= 0)
            {
                Hata("Lütfen geçerli bir tutar giriniz. (Örnek: 250 veya 250,00)");
                return false;
            }

            if (Math.Round(tutar, 2) != tutar)
            {
                Hata("Tutar en fazla 2 ondalık basamaklı olabilir.");
                return false;
            }

            return true;
        }

        // Hesap özeti fonksiyonu -> HesapOzet()
        private void HesapOzet()
        {
            Bilgi("Sayın " + m._adsoyad + ", 5 saniye içerisinde hesap özetiniz çıkarılacaktır. X Bank'ı tercih ettiğiniz için teşekkür ederiz.");
            bekliyor = true;
            sonrakiIslem = "ozet";
            bekleme.Start();
        }

        // Havale fonksiyonu -> Havale()
        private void Havale()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAlici.Text))
                {
                    Hata("Lütfen alıcının IBAN veya Hesap No bilgisini giriniz.");
                    return;
                }

                decimal tutar;
                if (!TutarOku(out tutar))
                {
                    return;
                }

                string hedef = txtAlici.Text.Trim().Replace(" ", "").ToUpperInvariant();

                if (hedef == h._IBAN || hedef == h._hesapNo)
                {
                    Hata("Kendi hesabınıza havale yapamazsınız.");
                    return;
                }

                if (tutar > h._bakiye)
                {
                    Hata("Yetersiz bakiye.");
                    return;
                }

                // ATM sınıfının okuyabilmesi için değerler hesap nesnesine aktarılıyor
                h._aliciHedef = hedef;
                h._islemTutari = tutar;

                if (atm.HavaleYap())
                {
                    BakiyeYaz();
                    txtİslemTutar.Clear();
                    txtAlici.Clear();
                    Bilgi("Havale işlemi başarılı. Alıcı: " + atm.SonAliciAdSoyad);
                }
                else
                {
                    Hata(atm.SonHata != "" ? atm.SonHata : "Havale yapılamadı.");
                }
            }
            catch (Exception)
            {
                Hata("Beklenmeyen bir hata oluştu.");
            }
            finally
            {
                h._islemTutari = 0;
                h._aliciHedef = "";
            }
        }

        // Para yatırma fonksiyonu -> ParaYatir()
        private void ParaYatir()
        {
            try
            {
                decimal tutar;
                if (!TutarOku(out tutar))
                {
                    return;
                }

                // ATM sınıfının okuyabilmesi için işlem tutarı aktif hesaba aktarılıyor
                h._islemTutari = tutar;

                if (atm.ParaYatir())
                {
                    BakiyeYaz();
                    txtİslemTutar.Clear();
                    Bilgi("Para yatırma işlemi başarılı.");
                }
                else
                {
                    Hata(atm.SonHata != "" ? atm.SonHata : "İşlem gerçekleştirilemedi.");
                }
            }
            catch (Exception)
            {
                Hata("Beklenmeyen bir hata oluştu.");
            }
            finally
            {
                h._islemTutari = 0;
            }
        }

        // Para çekme fonksiyonu -> ParaCek()
        private void ParaCek()
        {
            try
            {
                decimal tutar;
                if (!TutarOku(out tutar))
                {
                    return;
                }

                if (tutar > h._bakiye)
                {
                    Hata("Yetersiz bakiye.");
                    return;
                }

                // ATM sınıfının okuyabilmesi için işlem tutarı aktif hesaba aktarılıyor
                h._islemTutari = tutar;

                if (atm.ParaCek())
                {
                    BakiyeYaz();
                    txtİslemTutar.Clear();
                    Bilgi("Para çekme işlemi başarılı.");
                }
                else
                {
                    Hata(atm.SonHata != "" ? atm.SonHata : "İşlem gerçekleştirilemedi.");
                }
            }
            catch (Exception)
            {
                Hata("Beklenmeyen bir hata oluştu.");
            }
            finally
            {
                h._islemTutari = 0;
            }
        }

        // Açılışta renk ayarlamaları, class açılımı ve form ayarlaması için -> Tema fonksiyonu
        private void Tema()
        {
            // ----- Class ----- //
            m = Hesaplar.Oturum.Aktif._hesapSahibi;
            h = Hesaplar.Oturum.Aktif;
            atm = new Atmİslem();
            // ----- Class ----- //

            // ----- Fonksiyon ----- //
            BakiyeYaz();
            // ----- Fonksiyon ----- //

            // ----- Label ----- //
            lblİsim.Text = m._adsoyad;
            lblHesapNo.Text = h._hesapNo;
            lblIBAN.Text = h._IBAN;
            lblBakiye.ForeColor = Color.FromArgb(232, 205, 140);
            lblKartİade.ForeColor = Color.FromArgb(255, 180, 173);
            lblİslemSec.ForeColor = Color.FromArgb(11, 31, 63);
            lblİslemSecAciklama.ForeColor = Color.FromArgb(74, 85, 104);
            lblİslemTutar.ForeColor = Color.FromArgb(11, 31, 63);
            lblAlici.ForeColor = Color.FromArgb(11, 31, 63);
            lblParaCek.ForeColor = Color.FromArgb(255, 255, 255);
            lblParaYatir.ForeColor = Color.FromArgb(4, 120, 87);
            lblHavale.ForeColor = Color.FromArgb(255, 255, 255);
            lblHesapOzet.ForeColor = Color.FromArgb(11, 31, 63);
            // ----- Label ----- //


            // ------- Form ------- //
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            // ------- Form ------- //
        }

        public AnaPanelForm()
        {
            InitializeComponent();

            bekleme = new Timer();
            bekleme.Interval = 5000;
            bekleme.Tick += Bekleme_Tick;

            this.FormClosed += AnaPanelForm_FormClosed;
        }

        private void AnaPanelForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            bekleme.Stop();
            bekleme.Dispose();
        }

        private void Bekleme_Tick(object sender, EventArgs e)
        {
            bekleme.Stop();
            bekliyor = false;

            if (sonrakiIslem == "ozet")
            {
                using (HesapOzetiForm ozet = new HesapOzetiForm())
                {
                    ozet.ShowDialog();
                }
                this.Close();
            }
            else if (sonrakiIslem == "iade")
            {
                this.Close();
            }
        }

        private void AnaPanelForm_Load(object sender, EventArgs e)
        {
            try
            {
                Tema();
            }
            catch (Exception)
            {
                MessageBox.Show("Panel yüklenemedi. Lütfen tekrar giriş yapınız.", "X Bank Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void lblKartİade_Click(object sender, EventArgs e)
        {
            if (bekliyor) return;

            MessageBox.Show("5 saniye içerisinde kartınızı alıyorsunuz. Kendinize iyi bakın, X Bank'ı tercih ettiğiniz için teşekkür ederiz.", "X Bank Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            bekliyor = true;
            sonrakiIslem = "iade";
            bekleme.Start();
        }

        private void lblParaCek_Click(object sender, EventArgs e)
        {
            if (bekliyor) return;
            ParaCek();
        }

        private void lblHavale_Click(object sender, EventArgs e)
        {
            if (bekliyor) return;
            Havale();
        }

        private void lblParaYatir_Click(object sender, EventArgs e)
        {
            if (bekliyor) return;
            ParaYatir();
        }

        private void lblHesapOzet_Click(object sender, EventArgs e)
        {
            if (bekliyor) return;
            HesapOzet();
        }

        private void lblESP_Click(object sender, EventArgs e)
        {
           
        }
    }
}
