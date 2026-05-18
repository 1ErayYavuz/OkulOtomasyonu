namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin
{
    partial class OgretmenKayit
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
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnOgrtmSil = new System.Windows.Forms.Button();
            this.lblSifre = new System.Windows.Forms.Label();
            this.lblKad = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOgrtmTC = new System.Windows.Forms.TextBox();
            this.dgvOgrtmListesi = new System.Windows.Forms.DataGridView();
            this.btnOgretmenKaydet = new System.Windows.Forms.Button();
            this.txtOgrtmSifre = new System.Windows.Forms.TextBox();
            this.txtOgrtmKadi = new System.Windows.Forms.TextBox();
            this.txtOgrtmBrans = new System.Windows.Forms.TextBox();
            this.txtOgrtmSoyad = new System.Windows.Forms.TextBox();
            this.txtOgrtmAd = new System.Windows.Forms.TextBox();
            this.lblBilgi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrtmListesi)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.Location = new System.Drawing.Point(368, 306);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(149, 27);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnOgrtmSil
            // 
            this.btnOgrtmSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOgrtmSil.Location = new System.Drawing.Point(342, 587);
            this.btnOgrtmSil.Name = "btnOgrtmSil";
            this.btnOgrtmSil.Size = new System.Drawing.Size(187, 35);
            this.btnOgrtmSil.TabIndex = 30;
            this.btnOgrtmSil.Text = "Seçili Öğretmeni Sil";
            this.btnOgrtmSil.UseVisualStyleBackColor = true;
            this.btnOgrtmSil.Click += new System.EventHandler(this.btnOgrtmSil_Click);
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSifre.Location = new System.Drawing.Point(319, 240);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(48, 20);
            this.lblSifre.TabIndex = 29;
            this.lblSifre.Text = "Şifre: ";
            // 
            // lblKad
            // 
            this.lblKad.AutoSize = true;
            this.lblKad.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblKad.Location = new System.Drawing.Point(265, 196);
            this.lblKad.Name = "lblKad";
            this.lblKad.Size = new System.Drawing.Size(102, 20);
            this.lblKad.TabIndex = 28;
            this.lblKad.Text = "Kullanıcı Adı: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(312, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 20);
            this.label4.TabIndex = 27;
            this.label4.Text = "Brans: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(308, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 20);
            this.label3.TabIndex = 26;
            this.label3.Text = "Soyad: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(331, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 20);
            this.label2.TabIndex = 25;
            this.label2.Text = "Ad: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(309, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 20);
            this.label1.TabIndex = 24;
            this.label1.Text = "TC No: ";
            // 
            // txtOgrtmTC
            // 
            this.txtOgrtmTC.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.txtOgrtmTC.Location = new System.Drawing.Point(373, 20);
            this.txtOgrtmTC.Name = "txtOgrtmTC";
            this.txtOgrtmTC.Size = new System.Drawing.Size(156, 22);
            this.txtOgrtmTC.TabIndex = 0;
            // 
            // dgvOgrtmListesi
            // 
            this.dgvOgrtmListesi.AllowUserToAddRows = false;
            this.dgvOgrtmListesi.AllowUserToDeleteRows = false;
            this.dgvOgrtmListesi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOgrtmListesi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrtmListesi.Location = new System.Drawing.Point(11, 339);
            this.dgvOgrtmListesi.MultiSelect = false;
            this.dgvOgrtmListesi.Name = "dgvOgrtmListesi";
            this.dgvOgrtmListesi.ReadOnly = true;
            this.dgvOgrtmListesi.RowHeadersVisible = false;
            this.dgvOgrtmListesi.RowHeadersWidth = 51;
            this.dgvOgrtmListesi.RowTemplate.Height = 24;
            this.dgvOgrtmListesi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOgrtmListesi.Size = new System.Drawing.Size(816, 242);
            this.dgvOgrtmListesi.TabIndex = 8;
            this.dgvOgrtmListesi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrtmListesi_CellClick);
            // 
            // btnOgretmenKaydet
            // 
            this.btnOgretmenKaydet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOgretmenKaydet.Location = new System.Drawing.Point(368, 273);
            this.btnOgretmenKaydet.Name = "btnOgretmenKaydet";
            this.btnOgretmenKaydet.Size = new System.Drawing.Size(149, 27);
            this.btnOgretmenKaydet.TabIndex = 6;
            this.btnOgretmenKaydet.Text = "KAYDET";
            this.btnOgretmenKaydet.UseVisualStyleBackColor = true;
            this.btnOgretmenKaydet.Click += new System.EventHandler(this.btnOgretmenKaydet_Click);
            // 
            // txtOgrtmSifre
            // 
            this.txtOgrtmSifre.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.txtOgrtmSifre.Location = new System.Drawing.Point(373, 240);
            this.txtOgrtmSifre.Name = "txtOgrtmSifre";
            this.txtOgrtmSifre.Size = new System.Drawing.Size(156, 22);
            this.txtOgrtmSifre.TabIndex = 5;
            // 
            // txtOgrtmKadi
            // 
            this.txtOgrtmKadi.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.txtOgrtmKadi.Location = new System.Drawing.Point(373, 196);
            this.txtOgrtmKadi.Name = "txtOgrtmKadi";
            this.txtOgrtmKadi.Size = new System.Drawing.Size(156, 22);
            this.txtOgrtmKadi.TabIndex = 4;
            // 
            // txtOgrtmBrans
            // 
            this.txtOgrtmBrans.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.txtOgrtmBrans.Location = new System.Drawing.Point(373, 152);
            this.txtOgrtmBrans.Name = "txtOgrtmBrans";
            this.txtOgrtmBrans.Size = new System.Drawing.Size(156, 22);
            this.txtOgrtmBrans.TabIndex = 3;
            // 
            // txtOgrtmSoyad
            // 
            this.txtOgrtmSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.txtOgrtmSoyad.Location = new System.Drawing.Point(373, 108);
            this.txtOgrtmSoyad.Name = "txtOgrtmSoyad";
            this.txtOgrtmSoyad.Size = new System.Drawing.Size(156, 22);
            this.txtOgrtmSoyad.TabIndex = 2;
            // 
            // txtOgrtmAd
            // 
            this.txtOgrtmAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.txtOgrtmAd.Location = new System.Drawing.Point(373, 64);
            this.txtOgrtmAd.Name = "txtOgrtmAd";
            this.txtOgrtmAd.Size = new System.Drawing.Size(156, 22);
            this.txtOgrtmAd.TabIndex = 1;
            // 
            // lblBilgi
            // 
            this.lblBilgi.Location = new System.Drawing.Point(535, 240);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(303, 83);
            this.lblBilgi.TabIndex = 32;
            this.lblBilgi.Text = "BİLGİ:Eğer sistemde kayıtlı öğretmenin şifresini değiştirmek istiyorsaniz bu alan" +
    "ı doldurun boş geçer iseniz öğretmen şifresi aynı kalıcaktır.";
            // 
            // OgretmenKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(838, 643);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnOgrtmSil);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.lblKad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtOgrtmTC);
            this.Controls.Add(this.dgvOgrtmListesi);
            this.Controls.Add(this.btnOgretmenKaydet);
            this.Controls.Add(this.txtOgrtmSifre);
            this.Controls.Add(this.txtOgrtmKadi);
            this.Controls.Add(this.txtOgrtmBrans);
            this.Controls.Add(this.txtOgrtmSoyad);
            this.Controls.Add(this.txtOgrtmAd);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OgretmenKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğretmen Kayıt";
            this.Load += new System.EventHandler(this.OgretmenKayit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrtmListesi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnOgrtmSil;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.Label lblKad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOgrtmTC;
        private System.Windows.Forms.DataGridView dgvOgrtmListesi;
        private System.Windows.Forms.Button btnOgretmenKaydet;
        private System.Windows.Forms.TextBox txtOgrtmSifre;
        private System.Windows.Forms.TextBox txtOgrtmKadi;
        private System.Windows.Forms.TextBox txtOgrtmBrans;
        private System.Windows.Forms.TextBox txtOgrtmSoyad;
        private System.Windows.Forms.TextBox txtOgrtmAd;
        private System.Windows.Forms.Label lblBilgi;
    }
}