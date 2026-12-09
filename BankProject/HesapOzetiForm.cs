// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using xbank.dll;

namespace BankProject
{
    public partial class HesapOzetiForm : Form
    {
        Atmİslem atm;

        // Font ayarı
        Font normalFont = new Font("Segoe UI", 11);
        Font kalinFont = new Font("Segoe UI", 11, FontStyle.Bold);

        public HesapOzetiForm()
        {
            InitializeComponent();

            // Hesap aktifMi? 
            if (Hesaplar.Oturum.Aktif._hesapID <= 0)
            {
                throw new InvalidOperationException("Oturum açık değil.");
            }

            atm = new Atmİslem();

            this.FormClosed += HesapOzetiForm_FormClosed;
        }

        private void HesapOzetiForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            normalFont.Dispose();
            kalinFont.Dispose();
        }

        // Açılışta Data Grid View-Güvenlik-Veri kaynağı-Label-Form ayarlamaları için -> Ayar() Fonksiyonu
        private void Ayar()
        {
            dgvSonİslemler.ReadOnly = true;
            dgvSonİslemler.AllowUserToAddRows = false;
            dgvSonİslemler.AllowUserToDeleteRows = false;
            dgvSonİslemler.RowHeadersVisible = false;
            dgvSonİslemler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSonİslemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSonİslemler.BorderStyle = BorderStyle.None;
            dgvSonİslemler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSonİslemler.GridColor = Color.FromArgb(235, 232, 224);
            dgvSonİslemler.BackgroundColor = Color.White;
            dgvSonİslemler.RowTemplate.Height = 50;
            dgvSonİslemler.EnableHeadersVisualStyles = false;

            // kopyalama güvenliği
            dgvSonİslemler.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;

            // başlık (head)
            dgvSonİslemler.ColumnHeadersHeight = 40;
            dgvSonİslemler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 241, 230);
            dgvSonİslemler.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(74, 85, 104);
            dgvSonİslemler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // satırlar (rows)
            dgvSonİslemler.DefaultCellStyle.Font = normalFont;
            dgvSonİslemler.DefaultCellStyle.ForeColor = Color.FromArgb(11, 33, 63);
            dgvSonİslemler.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvSonİslemler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(11, 33, 63);

            // üst üste binmemesi için çıkar-ekle
            dgvSonİslemler.CellFormatting -= dgvHareketler_CellFormatting;
            dgvSonİslemler.CellFormatting += dgvHareketler_CellFormatting;

            // veri kaynağı
            DataTable dt = atm.SonIslemlerGetir();

            if (dt == null)
            {
                MessageBox.Show("İşlem bilgileri alınamadı.", "X Bank Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvSonİslemler.DataSource = dt;

            // işlem yoksa belirt
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Bu hesapta henüz işlem yok.", "X Bank Bilgilendirme",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (dgvSonİslemler.Columns.Count >= 5)
            {
                // başlık yazıları (head-text) 
                dgvSonİslemler.Columns[0].HeaderText = "İŞLEM";
                dgvSonİslemler.Columns[1].HeaderText = "KARŞI TARAF";
                dgvSonİslemler.Columns[2].HeaderText = "KARŞI IBAN";
                dgvSonİslemler.Columns[3].HeaderText = "TUTAR";
                dgvSonİslemler.Columns[4].HeaderText = "TARİH";

                // kesilmeleri önlemek için
                dgvSonİslemler.Columns[0].FillWeight = 115; // işlem türü
                dgvSonİslemler.Columns[1].FillWeight = 110; // karşı ad soyad
                dgvSonİslemler.Columns[2].FillWeight = 160; // karşı IBAN
                dgvSonİslemler.Columns[3].FillWeight = 95;  // tutar
                dgvSonİslemler.Columns[4].FillWeight = 100; // tarih
            }

            // ----- Label ----- //
            lblBaslikAciklama.ForeColor = Color.FromArgb(74, 85, 104);
            lblSonİslemler.ForeColor = Color.FromArgb(11, 31, 63);
            lblSonİslemlerAciklama.ForeColor = Color.FromArgb(74, 85, 104);
            lblUser.ForeColor = Color.FromArgb(11, 31, 63);
            lblUser.Text = Hesaplar.Oturum.Aktif._hesapSahibi._adsoyad;
            // ----- Label ----- //

            // ------- Form ------- //
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            // ------- Form ------- //

        }

        private void HesapOzetiForm_Load(object sender, EventArgs e)
        {
            try
            {
                Ayar();
            }
            catch (Exception err)
            {
                Debug.WriteLine("HesapOzeti hata: " + err.Message);
                MessageBox.Show("Hesap özeti şu an yüklenemedi. Lütfen daha sonra tekrar deneyin.",
                "X Bank Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        // IBAN gösterimi: TR45 **** **** 9012
        private string IbanMaskele(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
            {
                return "-";
            }

            iban = iban.Trim();

            if (iban.Length < 8)
            {
                return "****";
            }

            return iban.Substring(0, 4) + " **** **** " + iban.Substring(iban.Length - 4);
        }

        private void dgvHareketler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                // satır / sütun geçerli mi
                if (e.RowIndex < 0 || e.RowIndex >= dgvSonİslemler.Rows.Count || e.ColumnIndex < 0)
                {
                    return;
                }

                // 0. sütun: işlem türü
                var cell0 = dgvSonİslemler.Rows[e.RowIndex].Cells[0];
                if (cell0 == null || cell0.Value == null || cell0.Value == DBNull.Value)
                {
                    return;
                }

                string tur = cell0.Value.ToString().Trim();

                // gelir türleri
                bool gelir = (tur == "Yatır" || tur == "Havale Gelen");

                // renk tanımları
                Color renk = gelir ? Color.FromArgb(0, 128, 85) : Color.FromArgb(192, 57, 43);
                Color griRenk = Color.FromArgb(74, 85, 104);

                // sütun 0: işlem türü
                if (e.ColumnIndex == 0)
                {
                    string ad;
                    string ok;

                    if (tur == "Yatır")
                    {
                        ad = "Para Yatırma";
                        ok = "↑   ";
                    }
                    else if (tur == "Çek")
                    {
                        ad = "Para Çekme";
                        ok = "↓   ";
                    }
                    else if (tur == "Havale Giden")
                    {
                        ad = "Havale Gönderimi";
                        ok = "↗   ";
                    }
                    else if (tur == "Havale Gelen")
                    {
                        ad = "Gelen Havale";
                        ok = "↙   ";
                    }
                    else
                    {
                        ad = tur;
                        ok = gelir ? "↑   " : "↓   ";
                    }

                    e.Value = ok + ad;
                    e.CellStyle.ForeColor = renk;
                    e.FormattingApplied = true;
                }

                // sütun 1: karşı taraf ad soyad
                else if (e.ColumnIndex == 1)
                {
                    if (e.Value == null || e.Value == DBNull.Value || string.IsNullOrWhiteSpace(e.Value.ToString()))
                    {
                        e.Value = "-";
                    }
                    e.CellStyle.ForeColor = griRenk;
                    e.FormattingApplied = true;
                }

                // sütun 2: karşı IBAN (maskeli) == 2
                else if (e.ColumnIndex == 2)
                {
                    string iban = (e.Value == null || e.Value == DBNull.Value) ? "" : e.Value.ToString();
                    e.Value = IbanMaskele(iban);
                    e.CellStyle.ForeColor = griRenk;
                    e.FormattingApplied = true;
                }

                // sütun 3: tutar == 3
                else if (e.ColumnIndex == 3 && e.Value != null && e.Value != DBNull.Value)
                {
                    decimal tutar;

                    if (e.Value is decimal)
                    {
                        tutar = (decimal)e.Value;
                    }
                    else if (!decimal.TryParse(e.Value.ToString(), NumberStyles.Number,
                             CultureInfo.CurrentCulture, out tutar))
                    {
                        return;
                    }

                    // eksi veya sıfır tutar olmamalı
                    if (tutar <= 0)
                    {
                        e.Value = "Geçersiz tutar";
                        e.FormattingApplied = true;
                        return;
                    }

                    if (gelir)
                    {
                        e.Value = "+" + tutar.ToString("N2")+ " TL";
                    }
                    else
                    {
                        e.Value = "−" + tutar.ToString("N2") + " TL";
                    }

                    e.CellStyle.ForeColor = renk;
                    e.CellStyle.Font = kalinFont;
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    e.FormattingApplied = true;
                }

                // sütun 4: tarih == 4
                else if (e.ColumnIndex == 4 && e.Value != null && e.Value != DBNull.Value)
                {
                    DateTime tarih;

                    if (e.Value is DateTime)
                    {
                        tarih = (DateTime)e.Value;
                    }
                    else if (!DateTime.TryParse(e.Value.ToString(), out tarih))
                    {
                        return;
                    }

                    e.Value = tarih.ToString("dd.MM.yyyy HH:mm");
                    e.CellStyle.ForeColor = griRenk;
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    e.FormattingApplied = true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CellFormatting hata: " + ex.Message);
            }
        }

        private void lblAnaMenu_Click(object sender, EventArgs e)
        {
            AnaPanelForm anapanel = new AnaPanelForm();
            anapanel.ShowDialog();
            this.Close();
        }

        private void pictHome_Click(object sender, EventArgs e)
        {
            AnaPanelForm anapanel = new AnaPanelForm();
            anapanel.ShowDialog();
            this.Close();
        }
    }
}