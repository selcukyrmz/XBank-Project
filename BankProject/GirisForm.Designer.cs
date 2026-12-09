using System.Windows.Forms;

namespace BankProject
{
     public partial class GirisForm : Form
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GirisForm));
            this.lblBank = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pictKart = new System.Windows.Forms.PictureBox();
            this.pictKilit = new System.Windows.Forms.PictureBox();
            this.lblGirisYapBaslik = new System.Windows.Forms.Label();
            this.lblGirisYapBaslikAciklama = new System.Windows.Forms.Label();
            this.lblTC = new System.Windows.Forms.Label();
            this.lblSifre = new System.Windows.Forms.Label();
            this.pictGirisYap = new System.Windows.Forms.PictureBox();
            this.lblGirisYap2 = new System.Windows.Forms.Label();
            this.lblHesapOlustur = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.pictGizliGoz = new System.Windows.Forms.PictureBox();
            this.pictGoz = new System.Windows.Forms.PictureBox();
            this.lblCikis = new System.Windows.Forms.Label();
            this.lblSifreUnut = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictKart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictKilit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGirisYap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGizliGoz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGoz)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBank
            // 
            this.lblBank.AutoSize = true;
            this.lblBank.BackColor = System.Drawing.Color.Transparent;
            this.lblBank.Font = new System.Drawing.Font("Georgia", 37F, System.Drawing.FontStyle.Bold);
            this.lblBank.ForeColor = System.Drawing.Color.White;
            this.lblBank.Location = new System.Drawing.Point(189, 100);
            this.lblBank.Name = "lblBank";
            this.lblBank.Size = new System.Drawing.Size(237, 58);
            this.lblBank.TabIndex = 0;
            this.lblBank.Text = "X BANK";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Georgia", 65F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(74, 314);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(636, 297);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "Hesabınıza\r\ngüvenle giriş \r\nyapın.";
            // 
            // pictKart
            // 
            this.pictKart.BackColor = System.Drawing.Color.Transparent;
            this.pictKart.Image = ((System.Drawing.Image)(resources.GetObject("pictKart.Image")));
            this.pictKart.Location = new System.Drawing.Point(336, 769);
            this.pictKart.Name = "pictKart";
            this.pictKart.Size = new System.Drawing.Size(247, 170);
            this.pictKart.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictKart.TabIndex = 2;
            this.pictKart.TabStop = false;
            // 
            // pictKilit
            // 
            this.pictKilit.BackColor = System.Drawing.Color.Transparent;
            this.pictKilit.Image = ((System.Drawing.Image)(resources.GetObject("pictKilit.Image")));
            this.pictKilit.Location = new System.Drawing.Point(92, 756);
            this.pictKilit.Name = "pictKilit";
            this.pictKilit.Size = new System.Drawing.Size(172, 184);
            this.pictKilit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictKilit.TabIndex = 3;
            this.pictKilit.TabStop = false;
            // 
            // lblGirisYapBaslik
            // 
            this.lblGirisYapBaslik.AutoSize = true;
            this.lblGirisYapBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblGirisYapBaslik.Font = new System.Drawing.Font("Georgia", 33F, System.Drawing.FontStyle.Bold);
            this.lblGirisYapBaslik.ForeColor = System.Drawing.Color.Navy;
            this.lblGirisYapBaslik.Location = new System.Drawing.Point(1145, 245);
            this.lblGirisYapBaslik.Name = "lblGirisYapBaslik";
            this.lblGirisYapBaslik.Size = new System.Drawing.Size(234, 51);
            this.lblGirisYapBaslik.TabIndex = 4;
            this.lblGirisYapBaslik.Text = "Giriş Yap";
            // 
            // lblGirisYapBaslikAciklama
            // 
            this.lblGirisYapBaslikAciklama.AutoSize = true;
            this.lblGirisYapBaslikAciklama.BackColor = System.Drawing.Color.Transparent;
            this.lblGirisYapBaslikAciklama.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGirisYapBaslikAciklama.ForeColor = System.Drawing.Color.Navy;
            this.lblGirisYapBaslikAciklama.Location = new System.Drawing.Point(1149, 303);
            this.lblGirisYapBaslikAciklama.Name = "lblGirisYapBaslikAciklama";
            this.lblGirisYapBaslikAciklama.Size = new System.Drawing.Size(351, 30);
            this.lblGirisYapBaslikAciklama.TabIndex = 5;
            this.lblGirisYapBaslikAciklama.Text = "Devam etmek için bilgilerinizi giriniz.";
            // 
            // lblTC
            // 
            this.lblTC.AutoSize = true;
            this.lblTC.BackColor = System.Drawing.Color.Transparent;
            this.lblTC.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTC.ForeColor = System.Drawing.Color.DimGray;
            this.lblTC.Location = new System.Drawing.Point(1149, 367);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(309, 30);
            this.lblTC.TabIndex = 6;
            this.lblTC.Text = "TC Kimlik Numarası (11 Hane)";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.BackColor = System.Drawing.Color.Transparent;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifre.ForeColor = System.Drawing.Color.DimGray;
            this.lblSifre.Location = new System.Drawing.Point(1149, 495);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(58, 30);
            this.lblSifre.TabIndex = 7;
            this.lblSifre.Text = "Şifre";
            // 
            // pictGirisYap
            // 
            this.pictGirisYap.BackColor = System.Drawing.Color.Transparent;
            this.pictGirisYap.Image = ((System.Drawing.Image)(resources.GetObject("pictGirisYap.Image")));
            this.pictGirisYap.Location = new System.Drawing.Point(1337, 669);
            this.pictGirisYap.Name = "pictGirisYap";
            this.pictGirisYap.Size = new System.Drawing.Size(49, 34);
            this.pictGirisYap.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGirisYap.TabIndex = 8;
            this.pictGirisYap.TabStop = false;
            this.pictGirisYap.Click += new System.EventHandler(this.pictLogin_Click);
            // 
            // lblGirisYap2
            // 
            this.lblGirisYap2.AutoSize = true;
            this.lblGirisYap2.BackColor = System.Drawing.Color.Transparent;
            this.lblGirisYap2.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGirisYap2.ForeColor = System.Drawing.Color.White;
            this.lblGirisYap2.Location = new System.Drawing.Point(1386, 671);
            this.lblGirisYap2.Name = "lblGirisYap2";
            this.lblGirisYap2.Size = new System.Drawing.Size(113, 30);
            this.lblGirisYap2.TabIndex = 9;
            this.lblGirisYap2.Text = "GİRİŞ YAP";
            this.lblGirisYap2.Click += new System.EventHandler(this.lblGirisYap2_Click);
            // 
            // lblHesapOlustur
            // 
            this.lblHesapOlustur.AutoSize = true;
            this.lblHesapOlustur.BackColor = System.Drawing.Color.Transparent;
            this.lblHesapOlustur.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHesapOlustur.ForeColor = System.Drawing.Color.Black;
            this.lblHesapOlustur.Location = new System.Drawing.Point(1342, 772);
            this.lblHesapOlustur.Name = "lblHesapOlustur";
            this.lblHesapOlustur.Size = new System.Drawing.Size(181, 30);
            this.lblHesapOlustur.TabIndex = 10;
            this.lblHesapOlustur.Text = "HESAP OLUŞTUR";
            this.lblHesapOlustur.Click += new System.EventHandler(this.lblHesapOlustur_Click);
            // 
            // txtSifre
            // 
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.Location = new System.Drawing.Point(1162, 541);
            this.txtSifre.Multiline = true;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(250, 55);
            this.txtSifre.TabIndex = 11;
            // 
            // txtTC
            // 
            this.txtTC.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTC.Location = new System.Drawing.Point(1162, 414);
            this.txtTC.Multiline = true;
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(250, 55);
            this.txtTC.TabIndex = 12;
            // 
            // pictGizliGoz
            // 
            this.pictGizliGoz.BackColor = System.Drawing.Color.Transparent;
            this.pictGizliGoz.Image = ((System.Drawing.Image)(resources.GetObject("pictGizliGoz.Image")));
            this.pictGizliGoz.Location = new System.Drawing.Point(1675, 559);
            this.pictGizliGoz.Name = "pictGizliGoz";
            this.pictGizliGoz.Size = new System.Drawing.Size(38, 23);
            this.pictGizliGoz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGizliGoz.TabIndex = 13;
            this.pictGizliGoz.TabStop = false;
            this.pictGizliGoz.Click += new System.EventHandler(this.pictGoz_Click);
            // 
            // pictGoz
            // 
            this.pictGoz.BackColor = System.Drawing.Color.Transparent;
            this.pictGoz.Image = ((System.Drawing.Image)(resources.GetObject("pictGoz.Image")));
            this.pictGoz.Location = new System.Drawing.Point(1675, 559);
            this.pictGoz.Name = "pictGoz";
            this.pictGoz.Size = new System.Drawing.Size(38, 23);
            this.pictGoz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGoz.TabIndex = 14;
            this.pictGoz.TabStop = false;
            this.pictGoz.Click += new System.EventHandler(this.pictGizliGoz_Click);
            // 
            // lblCikis
            // 
            this.lblCikis.AutoSize = true;
            this.lblCikis.BackColor = System.Drawing.Color.Transparent;
            this.lblCikis.Font = new System.Drawing.Font("Unispace", 33F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCikis.ForeColor = System.Drawing.Color.Navy;
            this.lblCikis.Location = new System.Drawing.Point(1834, 26);
            this.lblCikis.Name = "lblCikis";
            this.lblCikis.Size = new System.Drawing.Size(77, 53);
            this.lblCikis.TabIndex = 15;
            this.lblCikis.Text = "X ";
            this.lblCikis.Click += new System.EventHandler(this.lblCikis_Click);
            // 
            // lblSifreUnut
            // 
            this.lblSifreUnut.AutoSize = true;
            this.lblSifreUnut.BackColor = System.Drawing.Color.Transparent;
            this.lblSifreUnut.Font = new System.Drawing.Font("Tahoma", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifreUnut.ForeColor = System.Drawing.Color.Navy;
            this.lblSifreUnut.Location = new System.Drawing.Point(1151, 608);
            this.lblSifreUnut.Name = "lblSifreUnut";
            this.lblSifreUnut.Size = new System.Drawing.Size(130, 18);
            this.lblSifreUnut.TabIndex = 16;
            this.lblSifreUnut.Text = "Şifremi Unuttum";
            this.lblSifreUnut.Click += new System.EventHandler(this.lblSifreUnut_Click);
            // 
            // GirisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.lblSifreUnut);
            this.Controls.Add(this.lblCikis);
            this.Controls.Add(this.pictGoz);
            this.Controls.Add(this.pictGizliGoz);
            this.Controls.Add(this.txtTC);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblHesapOlustur);
            this.Controls.Add(this.lblGirisYap2);
            this.Controls.Add(this.pictGirisYap);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.lblTC);
            this.Controls.Add(this.lblGirisYapBaslikAciklama);
            this.Controls.Add(this.lblGirisYapBaslik);
            this.Controls.Add(this.pictKilit);
            this.Controls.Add(this.pictKart);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblBank);
            this.Name = "GirisForm";
            this.Text = "GirisForm";
            this.Load += new System.EventHandler(this.GirisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictKart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictKilit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGirisYap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGizliGoz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGoz)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.PictureBox pictKart;
        private System.Windows.Forms.PictureBox pictKilit;
        private System.Windows.Forms.Label lblGirisYapBaslik;
        private System.Windows.Forms.Label lblGirisYapBaslikAciklama;
        private Label lblTC;
        private Label lblSifre;
        private PictureBox pictGirisYap;
        private Label lblGirisYap2;
        private Label lblHesapOlustur;
        private TextBox txtSifre;
        private TextBox txtTC;
        private PictureBox pictGizliGoz;
        private PictureBox pictGoz;
        private Label lblCikis;
        private Label lblSifreUnut;
    }
}

