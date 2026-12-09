namespace BankProject
{
    partial class HesapOzetiForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HesapOzetiForm));
            this.dgvSonİslemler = new System.Windows.Forms.DataGridView();
            this.lblAnaMenu = new System.Windows.Forms.Label();
            this.pictEv = new System.Windows.Forms.PictureBox();
            this.lblBank = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblBaslikAciklama = new System.Windows.Forms.Label();
            this.pictFis = new System.Windows.Forms.PictureBox();
            this.pictTarih = new System.Windows.Forms.PictureBox();
            this.lblSonİslemlerAciklama = new System.Windows.Forms.Label();
            this.lblSonİslemler = new System.Windows.Forms.Label();
            this.pictKullanici = new System.Windows.Forms.PictureBox();
            this.lblUser = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonİslemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictEv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictFis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictTarih)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictKullanici)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSonİslemler
            // 
            this.dgvSonİslemler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSonİslemler.Location = new System.Drawing.Point(1108, 257);
            this.dgvSonİslemler.Name = "dgvSonİslemler";
            this.dgvSonİslemler.Size = new System.Drawing.Size(664, 552);
            this.dgvSonİslemler.TabIndex = 1;
            this.dgvSonİslemler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvHareketler_CellFormatting);
            // 
            // lblAnaMenu
            // 
            this.lblAnaMenu.AutoSize = true;
            this.lblAnaMenu.BackColor = System.Drawing.Color.Transparent;
            this.lblAnaMenu.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAnaMenu.ForeColor = System.Drawing.Color.White;
            this.lblAnaMenu.Location = new System.Drawing.Point(1330, 850);
            this.lblAnaMenu.Name = "lblAnaMenu";
            this.lblAnaMenu.Size = new System.Drawing.Size(262, 37);
            this.lblAnaMenu.TabIndex = 2;
            this.lblAnaMenu.Text = "ANA MENÜYE DÖN";
            this.lblAnaMenu.Click += new System.EventHandler(this.lblAnaMenu_Click);
            // 
            // pictEv
            // 
            this.pictEv.BackColor = System.Drawing.Color.Transparent;
            this.pictEv.Image = ((System.Drawing.Image)(resources.GetObject("pictEv.Image")));
            this.pictEv.Location = new System.Drawing.Point(1278, 851);
            this.pictEv.Name = "pictEv";
            this.pictEv.Size = new System.Drawing.Size(50, 37);
            this.pictEv.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictEv.TabIndex = 3;
            this.pictEv.TabStop = false;
            this.pictEv.Click += new System.EventHandler(this.pictHome_Click);
            // 
            // lblBank
            // 
            this.lblBank.AutoSize = true;
            this.lblBank.BackColor = System.Drawing.Color.Transparent;
            this.lblBank.Font = new System.Drawing.Font("Georgia", 37F, System.Drawing.FontStyle.Bold);
            this.lblBank.ForeColor = System.Drawing.Color.White;
            this.lblBank.Location = new System.Drawing.Point(169, 88);
            this.lblBank.Name = "lblBank";
            this.lblBank.Size = new System.Drawing.Size(237, 58);
            this.lblBank.TabIndex = 4;
            this.lblBank.Text = "X BANK";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Georgia", 65.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(73, 257);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(748, 198);
            this.lblBaslik.TabIndex = 5;
            this.lblBaslik.Text = "Hesap Hareketleri\r\nve Dekont";
            // 
            // lblBaslikAciklama
            // 
            this.lblBaslikAciklama.AutoSize = true;
            this.lblBaslikAciklama.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslikAciklama.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslikAciklama.ForeColor = System.Drawing.Color.White;
            this.lblBaslikAciklama.Location = new System.Drawing.Point(83, 508);
            this.lblBaslikAciklama.Name = "lblBaslikAciklama";
            this.lblBaslikAciklama.Size = new System.Drawing.Size(461, 40);
            this.lblBaslikAciklama.TabIndex = 6;
            this.lblBaslikAciklama.Text = "Tüm İşlemleriniz şeffaf ve güvende.";
            // 
            // pictFis
            // 
            this.pictFis.BackColor = System.Drawing.Color.Transparent;
            this.pictFis.Image = ((System.Drawing.Image)(resources.GetObject("pictFis.Image")));
            this.pictFis.Location = new System.Drawing.Point(90, 748);
            this.pictFis.Name = "pictFis";
            this.pictFis.Size = new System.Drawing.Size(236, 236);
            this.pictFis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictFis.TabIndex = 8;
            this.pictFis.TabStop = false;
            // 
            // pictTarih
            // 
            this.pictTarih.BackColor = System.Drawing.Color.Transparent;
            this.pictTarih.Image = ((System.Drawing.Image)(resources.GetObject("pictTarih.Image")));
            this.pictTarih.Location = new System.Drawing.Point(368, 775);
            this.pictTarih.Name = "pictTarih";
            this.pictTarih.Size = new System.Drawing.Size(189, 209);
            this.pictTarih.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictTarih.TabIndex = 9;
            this.pictTarih.TabStop = false;
            // 
            // lblSonİslemlerAciklama
            // 
            this.lblSonİslemlerAciklama.AutoSize = true;
            this.lblSonİslemlerAciklama.BackColor = System.Drawing.Color.Transparent;
            this.lblSonİslemlerAciklama.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonİslemlerAciklama.ForeColor = System.Drawing.Color.Navy;
            this.lblSonİslemlerAciklama.Location = new System.Drawing.Point(1103, 197);
            this.lblSonİslemlerAciklama.Name = "lblSonİslemlerAciklama";
            this.lblSonİslemlerAciklama.Size = new System.Drawing.Size(511, 30);
            this.lblSonİslemlerAciklama.TabIndex = 12;
            this.lblSonİslemlerAciklama.Text = "Hesabınızdaki en son hareketler aşağıda listelenmiştir.";
            // 
            // lblSonİslemler
            // 
            this.lblSonİslemler.AutoSize = true;
            this.lblSonİslemler.BackColor = System.Drawing.Color.Transparent;
            this.lblSonİslemler.Font = new System.Drawing.Font("Georgia", 33F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSonİslemler.ForeColor = System.Drawing.Color.Navy;
            this.lblSonİslemler.Location = new System.Drawing.Point(1099, 139);
            this.lblSonİslemler.Name = "lblSonİslemler";
            this.lblSonİslemler.Size = new System.Drawing.Size(311, 51);
            this.lblSonİslemler.TabIndex = 11;
            this.lblSonİslemler.Text = "Son İşlemler";
            // 
            // pictKullanici
            // 
            this.pictKullanici.BackColor = System.Drawing.Color.Transparent;
            this.pictKullanici.Image = ((System.Drawing.Image)(resources.GetObject("pictKullanici.Image")));
            this.pictKullanici.Location = new System.Drawing.Point(1048, 30);
            this.pictKullanici.Name = "pictKullanici";
            this.pictKullanici.Size = new System.Drawing.Size(64, 60);
            this.pictKullanici.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictKullanici.TabIndex = 13;
            this.pictKullanici.TabStop = false;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUser.ForeColor = System.Drawing.Color.Navy;
            this.lblUser.Location = new System.Drawing.Point(1118, 44);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(18, 30);
            this.lblUser.TabIndex = 14;
            this.lblUser.Text = ".";
            // 
            // HesapOzetiForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.pictKullanici);
            this.Controls.Add(this.lblSonİslemlerAciklama);
            this.Controls.Add(this.lblSonİslemler);
            this.Controls.Add(this.pictTarih);
            this.Controls.Add(this.pictFis);
            this.Controls.Add(this.lblBaslikAciklama);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblBank);
            this.Controls.Add(this.pictEv);
            this.Controls.Add(this.lblAnaMenu);
            this.Controls.Add(this.dgvSonİslemler);
            this.Name = "HesapOzetiForm";
            this.Text = "HesapOzetiForm";
            this.Load += new System.EventHandler(this.HesapOzetiForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonİslemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictEv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictFis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictTarih)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictKullanici)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvSonİslemler;
        private System.Windows.Forms.Label lblAnaMenu;
        private System.Windows.Forms.PictureBox pictEv;
        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblBaslikAciklama;
        private System.Windows.Forms.PictureBox pictFis;
        private System.Windows.Forms.PictureBox pictTarih;
        private System.Windows.Forms.Label lblSonİslemlerAciklama;
        private System.Windows.Forms.Label lblSonİslemler;
        private System.Windows.Forms.PictureBox pictKullanici;
        private System.Windows.Forms.Label lblUser;
    }
}