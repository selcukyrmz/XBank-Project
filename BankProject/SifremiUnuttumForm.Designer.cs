namespace BankProject
{
    partial class SifremiUnuttumForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SifremiUnuttumForm));
            this.lblBank = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblSifremiUnuttumBaslikAciklama = new System.Windows.Forms.Label();
            this.lblSifremiUnuttumBaslik = new System.Windows.Forms.Label();
            this.lblTC = new System.Windows.Forms.Label();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.lblYeniSifre = new System.Windows.Forms.Label();
            this.lblYeniSifreTekrar = new System.Windows.Forms.Label();
            this.lblSifreyiSifirla = new System.Windows.Forms.Label();
            this.pictSifirla = new System.Windows.Forms.PictureBox();
            this.lblGirisEkraninaDon = new System.Windows.Forms.Label();
            this.pictGeriDon = new System.Windows.Forms.PictureBox();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.txtYeniSifreTekrar = new System.Windows.Forms.TextBox();
            this.pictGoz = new System.Windows.Forms.PictureBox();
            this.pictGizliGoz = new System.Windows.Forms.PictureBox();
            this.pictGizliGoz2 = new System.Windows.Forms.PictureBox();
            this.pictGoz2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictSifirla)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGeriDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGoz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGizliGoz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGizliGoz2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGoz2)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBank
            // 
            this.lblBank.AutoSize = true;
            this.lblBank.BackColor = System.Drawing.Color.Transparent;
            this.lblBank.Font = new System.Drawing.Font("Georgia", 37F, System.Drawing.FontStyle.Bold);
            this.lblBank.ForeColor = System.Drawing.Color.White;
            this.lblBank.Location = new System.Drawing.Point(189, 99);
            this.lblBank.Name = "lblBank";
            this.lblBank.Size = new System.Drawing.Size(237, 58);
            this.lblBank.TabIndex = 1;
            this.lblBank.Text = "X BANK";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Georgia", 68F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(102, 346);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(568, 312);
            this.lblBaslik.TabIndex = 2;
            this.lblBaslik.Text = "Hesabınıza\r\nyeniden\r\nerişin.";
            // 
            // lblSifremiUnuttumBaslikAciklama
            // 
            this.lblSifremiUnuttumBaslikAciklama.AutoSize = true;
            this.lblSifremiUnuttumBaslikAciklama.BackColor = System.Drawing.Color.Transparent;
            this.lblSifremiUnuttumBaslikAciklama.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifremiUnuttumBaslikAciklama.ForeColor = System.Drawing.Color.Gray;
            this.lblSifremiUnuttumBaslikAciklama.Location = new System.Drawing.Point(1152, 217);
            this.lblSifremiUnuttumBaslikAciklama.Name = "lblSifremiUnuttumBaslikAciklama";
            this.lblSifremiUnuttumBaslikAciklama.Size = new System.Drawing.Size(453, 30);
            this.lblSifremiUnuttumBaslikAciklama.TabIndex = 7;
            this.lblSifremiUnuttumBaslikAciklama.Text = "Kimliğinizi doğrulayın ve yeni şifrenizi belirleyin.";
            // 
            // lblSifremiUnuttumBaslik
            // 
            this.lblSifremiUnuttumBaslik.AutoSize = true;
            this.lblSifremiUnuttumBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblSifremiUnuttumBaslik.Font = new System.Drawing.Font("Georgia", 33F, System.Drawing.FontStyle.Bold);
            this.lblSifremiUnuttumBaslik.ForeColor = System.Drawing.Color.Navy;
            this.lblSifremiUnuttumBaslik.Location = new System.Drawing.Point(1148, 159);
            this.lblSifremiUnuttumBaslik.Name = "lblSifremiUnuttumBaslik";
            this.lblSifremiUnuttumBaslik.Size = new System.Drawing.Size(410, 51);
            this.lblSifremiUnuttumBaslik.TabIndex = 6;
            this.lblSifremiUnuttumBaslik.Text = "Şifremi Unuttum";
            // 
            // lblTC
            // 
            this.lblTC.AutoSize = true;
            this.lblTC.BackColor = System.Drawing.Color.Transparent;
            this.lblTC.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTC.ForeColor = System.Drawing.Color.Navy;
            this.lblTC.Location = new System.Drawing.Point(1152, 264);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(309, 30);
            this.lblTC.TabIndex = 8;
            this.lblTC.Text = "TC Kimlik Numarası (11 Hane)";
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.BackColor = System.Drawing.Color.Transparent;
            this.lblAdSoyad.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdSoyad.ForeColor = System.Drawing.Color.Navy;
            this.lblAdSoyad.Location = new System.Drawing.Point(1152, 379);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(107, 30);
            this.lblAdSoyad.TabIndex = 9;
            this.lblAdSoyad.Text = "Ad Soyad";
            // 
            // lblYeniSifre
            // 
            this.lblYeniSifre.AutoSize = true;
            this.lblYeniSifre.BackColor = System.Drawing.Color.Transparent;
            this.lblYeniSifre.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYeniSifre.ForeColor = System.Drawing.Color.Navy;
            this.lblYeniSifre.Location = new System.Drawing.Point(1152, 489);
            this.lblYeniSifre.Name = "lblYeniSifre";
            this.lblYeniSifre.Size = new System.Drawing.Size(105, 30);
            this.lblYeniSifre.TabIndex = 10;
            this.lblYeniSifre.Text = "Yeni Şifre";
            // 
            // lblYeniSifreTekrar
            // 
            this.lblYeniSifreTekrar.AutoSize = true;
            this.lblYeniSifreTekrar.BackColor = System.Drawing.Color.Transparent;
            this.lblYeniSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYeniSifreTekrar.ForeColor = System.Drawing.Color.Navy;
            this.lblYeniSifreTekrar.Location = new System.Drawing.Point(1152, 602);
            this.lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
            this.lblYeniSifreTekrar.Size = new System.Drawing.Size(187, 30);
            this.lblYeniSifreTekrar.TabIndex = 11;
            this.lblYeniSifreTekrar.Text = "Yeni Şifre (Tekrar)";
            // 
            // lblSifreyiSifirla
            // 
            this.lblSifreyiSifirla.AutoSize = true;
            this.lblSifreyiSifirla.BackColor = System.Drawing.Color.Transparent;
            this.lblSifreyiSifirla.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifreyiSifirla.ForeColor = System.Drawing.Color.White;
            this.lblSifreyiSifirla.Location = new System.Drawing.Point(1365, 767);
            this.lblSifreyiSifirla.Name = "lblSifreyiSifirla";
            this.lblSifreyiSifirla.Size = new System.Drawing.Size(193, 32);
            this.lblSifreyiSifirla.TabIndex = 13;
            this.lblSifreyiSifirla.Text = "ŞİFREYİ SIFIRLA";
            this.lblSifreyiSifirla.Click += new System.EventHandler(this.lblSifreyiSifirla_Click);
            // 
            // pictSifirla
            // 
            this.pictSifirla.BackColor = System.Drawing.Color.Transparent;
            this.pictSifirla.Image = ((System.Drawing.Image)(resources.GetObject("pictSifirla.Image")));
            this.pictSifirla.Location = new System.Drawing.Point(1317, 763);
            this.pictSifirla.Name = "pictSifirla";
            this.pictSifirla.Size = new System.Drawing.Size(47, 40);
            this.pictSifirla.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictSifirla.TabIndex = 12;
            this.pictSifirla.TabStop = false;
            // 
            // lblGirisEkraninaDon
            // 
            this.lblGirisEkraninaDon.AutoSize = true;
            this.lblGirisEkraninaDon.BackColor = System.Drawing.Color.Transparent;
            this.lblGirisEkraninaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGirisEkraninaDon.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblGirisEkraninaDon.Location = new System.Drawing.Point(1337, 854);
            this.lblGirisEkraninaDon.Name = "lblGirisEkraninaDon";
            this.lblGirisEkraninaDon.Size = new System.Drawing.Size(257, 32);
            this.lblGirisEkraninaDon.TabIndex = 15;
            this.lblGirisEkraninaDon.Text = "GİRİŞ EKRANINA DÖN";
            this.lblGirisEkraninaDon.Click += new System.EventHandler(this.lblGirisEkraninaDon_Click);
            // 
            // pictGeriDon
            // 
            this.pictGeriDon.BackColor = System.Drawing.Color.Transparent;
            this.pictGeriDon.Image = ((System.Drawing.Image)(resources.GetObject("pictGeriDon.Image")));
            this.pictGeriDon.Location = new System.Drawing.Point(1289, 850);
            this.pictGeriDon.Name = "pictGeriDon";
            this.pictGeriDon.Size = new System.Drawing.Size(47, 40);
            this.pictGeriDon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGeriDon.TabIndex = 16;
            this.pictGeriDon.TabStop = false;
            // 
            // txtTC
            // 
            this.txtTC.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTC.Location = new System.Drawing.Point(1165, 309);
            this.txtTC.Multiline = true;
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(250, 55);
            this.txtTC.TabIndex = 18;
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtAdSoyad.Location = new System.Drawing.Point(1165, 423);
            this.txtAdSoyad.Multiline = true;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(250, 55);
            this.txtAdSoyad.TabIndex = 17;
            // 
            // txtYeniSifre
            // 
            this.txtYeniSifre.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYeniSifre.Location = new System.Drawing.Point(1165, 534);
            this.txtYeniSifre.Multiline = true;
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(250, 55);
            this.txtYeniSifre.TabIndex = 20;
            // 
            // txtYeniSifreTekrar
            // 
            this.txtYeniSifreTekrar.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYeniSifreTekrar.Location = new System.Drawing.Point(1165, 647);
            this.txtYeniSifreTekrar.Multiline = true;
            this.txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            this.txtYeniSifreTekrar.Size = new System.Drawing.Size(250, 55);
            this.txtYeniSifreTekrar.TabIndex = 19;
            // 
            // pictGoz
            // 
            this.pictGoz.BackColor = System.Drawing.Color.Transparent;
            this.pictGoz.Image = ((System.Drawing.Image)(resources.GetObject("pictGoz.Image")));
            this.pictGoz.Location = new System.Drawing.Point(1676, 550);
            this.pictGoz.Name = "pictGoz";
            this.pictGoz.Size = new System.Drawing.Size(38, 23);
            this.pictGoz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGoz.TabIndex = 22;
            this.pictGoz.TabStop = false;
            this.pictGoz.Click += new System.EventHandler(this.pictGoz_Click);
            // 
            // pictGizliGoz
            // 
            this.pictGizliGoz.BackColor = System.Drawing.Color.Transparent;
            this.pictGizliGoz.Image = ((System.Drawing.Image)(resources.GetObject("pictGizliGoz.Image")));
            this.pictGizliGoz.Location = new System.Drawing.Point(1676, 550);
            this.pictGizliGoz.Name = "pictGizliGoz";
            this.pictGizliGoz.Size = new System.Drawing.Size(38, 23);
            this.pictGizliGoz.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGizliGoz.TabIndex = 21;
            this.pictGizliGoz.TabStop = false;
            this.pictGizliGoz.Click += new System.EventHandler(this.pictGizliGoz_Click);
            // 
            // pictGizliGoz2
            // 
            this.pictGizliGoz2.BackColor = System.Drawing.Color.Transparent;
            this.pictGizliGoz2.Image = ((System.Drawing.Image)(resources.GetObject("pictGizliGoz2.Image")));
            this.pictGizliGoz2.Location = new System.Drawing.Point(1676, 661);
            this.pictGizliGoz2.Name = "pictGizliGoz2";
            this.pictGizliGoz2.Size = new System.Drawing.Size(38, 23);
            this.pictGizliGoz2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGizliGoz2.TabIndex = 23;
            this.pictGizliGoz2.TabStop = false;
            this.pictGizliGoz2.Click += new System.EventHandler(this.pictGizliGoz2_Click);
            // 
            // pictGoz2
            // 
            this.pictGoz2.BackColor = System.Drawing.Color.Transparent;
            this.pictGoz2.Image = ((System.Drawing.Image)(resources.GetObject("pictGoz2.Image")));
            this.pictGoz2.Location = new System.Drawing.Point(1676, 661);
            this.pictGoz2.Name = "pictGoz2";
            this.pictGoz2.Size = new System.Drawing.Size(38, 23);
            this.pictGoz2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictGoz2.TabIndex = 24;
            this.pictGoz2.TabStop = false;
            this.pictGoz2.Click += new System.EventHandler(this.pictGoz2_Click);
            // 
            // SifremiUnuttumForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.pictGoz2);
            this.Controls.Add(this.pictGizliGoz2);
            this.Controls.Add(this.pictGoz);
            this.Controls.Add(this.pictGizliGoz);
            this.Controls.Add(this.txtYeniSifre);
            this.Controls.Add(this.txtYeniSifreTekrar);
            this.Controls.Add(this.txtTC);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.pictGeriDon);
            this.Controls.Add(this.lblGirisEkraninaDon);
            this.Controls.Add(this.lblSifreyiSifirla);
            this.Controls.Add(this.pictSifirla);
            this.Controls.Add(this.lblYeniSifreTekrar);
            this.Controls.Add(this.lblYeniSifre);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.lblTC);
            this.Controls.Add(this.lblSifremiUnuttumBaslikAciklama);
            this.Controls.Add(this.lblSifremiUnuttumBaslik);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblBank);
            this.Name = "SifremiUnuttumForm";
            this.Text = "SifremiUnuttumForm";
            this.Load += new System.EventHandler(this.SifremiUnuttumForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictSifirla)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGeriDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGoz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGizliGoz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGizliGoz2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictGoz2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblSifremiUnuttumBaslikAciklama;
        private System.Windows.Forms.Label lblSifremiUnuttumBaslik;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.Label lblYeniSifre;
        private System.Windows.Forms.Label lblYeniSifreTekrar;
        private System.Windows.Forms.Label lblSifreyiSifirla;
        private System.Windows.Forms.PictureBox pictSifirla;
        private System.Windows.Forms.Label lblGirisEkraninaDon;
        private System.Windows.Forms.PictureBox pictGeriDon;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.TextBox txtYeniSifreTekrar;
        private System.Windows.Forms.PictureBox pictGoz;
        private System.Windows.Forms.PictureBox pictGizliGoz;
        private System.Windows.Forms.PictureBox pictGizliGoz2;
        private System.Windows.Forms.PictureBox pictGoz2;
    }
}