namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin
{
    partial class OgrenciKayit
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
            this.txtOgrAra = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtOgrTC = new System.Windows.Forms.TextBox();
            this.dgvOgrenciListesi = new System.Windows.Forms.DataGridView();
            this.btnOgrGuncelle = new System.Windows.Forms.Button();
            this.btnOgrSil = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOgrenciKaydet = new System.Windows.Forms.Button();
            this.txtOgrSifre = new System.Windows.Forms.TextBox();
            this.txtOgrKadi = new System.Windows.Forms.TextBox();
            this.txtOgrSinif = new System.Windows.Forms.TextBox();
            this.txtOgrBolum = new System.Windows.Forms.TextBox();
            this.txtOgrSoyad = new System.Windows.Forms.TextBox();
            this.txtOgrAd = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciListesi)).BeginInit();
            this.SuspendLayout();
            // 
            // txtOgrAra
            // 
            this.txtOgrAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtOgrAra.ForeColor = System.Drawing.Color.Black;
            this.txtOgrAra.Location = new System.Drawing.Point(673, 310);
            this.txtOgrAra.Name = "txtOgrAra";
            this.txtOgrAra.Size = new System.Drawing.Size(156, 27);
            this.txtOgrAra.TabIndex = 10;
            this.txtOgrAra.TextChanged += new System.EventHandler(this.txtOgrAra_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(720, 287);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 20);
            this.label9.TabIndex = 40;
            this.label9.Text = "(Ad/TC)";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(708, 270);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 20);
            this.label8.TabIndex = 39;
            this.label8.Text = "Öğrenci Ara:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(280, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(58, 20);
            this.label7.TabIndex = 38;
            this.label7.Text = "TC No: ";
            // 
            // txtOgrTC
            // 
            this.txtOgrTC.Location = new System.Drawing.Point(344, 30);
            this.txtOgrTC.Name = "txtOgrTC";
            this.txtOgrTC.Size = new System.Drawing.Size(158, 22);
            this.txtOgrTC.TabIndex = 0;
            // 
            // dgvOgrenciListesi
            // 
            this.dgvOgrenciListesi.AllowUserToAddRows = false;
            this.dgvOgrenciListesi.AllowUserToDeleteRows = false;
            this.dgvOgrenciListesi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOgrenciListesi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciListesi.Location = new System.Drawing.Point(8, 353);
            this.dgvOgrenciListesi.Name = "dgvOgrenciListesi";
            this.dgvOgrenciListesi.ReadOnly = true;
            this.dgvOgrenciListesi.RowHeadersWidth = 51;
            this.dgvOgrenciListesi.RowTemplate.Height = 24;
            this.dgvOgrenciListesi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOgrenciListesi.Size = new System.Drawing.Size(822, 271);
            this.dgvOgrenciListesi.TabIndex = 11;
            this.dgvOgrenciListesi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciListesi_CellClick);
            // 
            // btnOgrGuncelle
            // 
            this.btnOgrGuncelle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOgrGuncelle.Location = new System.Drawing.Point(508, 136);
            this.btnOgrGuncelle.Name = "btnOgrGuncelle";
            this.btnOgrGuncelle.Size = new System.Drawing.Size(154, 36);
            this.btnOgrGuncelle.TabIndex = 8;
            this.btnOgrGuncelle.Text = "Güncelle";
            this.btnOgrGuncelle.UseVisualStyleBackColor = true;
            this.btnOgrGuncelle.Click += new System.EventHandler(this.btnOgrGuncelle_Click);
            // 
            // btnOgrSil
            // 
            this.btnOgrSil.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOgrSil.Location = new System.Drawing.Point(508, 181);
            this.btnOgrSil.Name = "btnOgrSil";
            this.btnOgrSil.Size = new System.Drawing.Size(154, 57);
            this.btnOgrSil.TabIndex = 9;
            this.btnOgrSil.Text = "Seçilen Öğrenciyi Sil";
            this.btnOgrSil.UseVisualStyleBackColor = true;
            this.btnOgrSil.Click += new System.EventHandler(this.btnOgrSil_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(294, 287);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 20);
            this.label6.TabIndex = 33;
            this.label6.Text = "Şifre:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(240, 243);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 20);
            this.label5.TabIndex = 32;
            this.label5.Text = "Kullanıcı Adı:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(290, 199);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 20);
            this.label4.TabIndex = 31;
            this.label4.Text = "Sınıf: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(277, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 20);
            this.label3.TabIndex = 30;
            this.label3.Text = "Bölüm: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(279, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 20);
            this.label2.TabIndex = 29;
            this.label2.Text = "Soyad: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(302, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 20);
            this.label1.TabIndex = 28;
            this.label1.Text = "Ad: ";
            // 
            // btnOgrenciKaydet
            // 
            this.btnOgrenciKaydet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOgrenciKaydet.Location = new System.Drawing.Point(508, 94);
            this.btnOgrenciKaydet.Name = "btnOgrenciKaydet";
            this.btnOgrenciKaydet.Size = new System.Drawing.Size(154, 36);
            this.btnOgrenciKaydet.TabIndex = 7;
            this.btnOgrenciKaydet.Text = "KAYDET";
            this.btnOgrenciKaydet.UseVisualStyleBackColor = true;
            this.btnOgrenciKaydet.Click += new System.EventHandler(this.btnOgrenciKaydet_Click);
            // 
            // txtOgrSifre
            // 
            this.txtOgrSifre.Location = new System.Drawing.Point(344, 287);
            this.txtOgrSifre.Name = "txtOgrSifre";
            this.txtOgrSifre.Size = new System.Drawing.Size(158, 22);
            this.txtOgrSifre.TabIndex = 6;
            // 
            // txtOgrKadi
            // 
            this.txtOgrKadi.Location = new System.Drawing.Point(344, 243);
            this.txtOgrKadi.Name = "txtOgrKadi";
            this.txtOgrKadi.Size = new System.Drawing.Size(158, 22);
            this.txtOgrKadi.TabIndex = 5;
            // 
            // txtOgrSinif
            // 
            this.txtOgrSinif.Location = new System.Drawing.Point(344, 199);
            this.txtOgrSinif.Name = "txtOgrSinif";
            this.txtOgrSinif.Size = new System.Drawing.Size(158, 22);
            this.txtOgrSinif.TabIndex = 4;
            // 
            // txtOgrBolum
            // 
            this.txtOgrBolum.Location = new System.Drawing.Point(344, 155);
            this.txtOgrBolum.Name = "txtOgrBolum";
            this.txtOgrBolum.Size = new System.Drawing.Size(158, 22);
            this.txtOgrBolum.TabIndex = 3;
            // 
            // txtOgrSoyad
            // 
            this.txtOgrSoyad.Location = new System.Drawing.Point(344, 111);
            this.txtOgrSoyad.Name = "txtOgrSoyad";
            this.txtOgrSoyad.Size = new System.Drawing.Size(158, 22);
            this.txtOgrSoyad.TabIndex = 2;
            // 
            // txtOgrAd
            // 
            this.txtOgrAd.Location = new System.Drawing.Point(344, 67);
            this.txtOgrAd.Name = "txtOgrAd";
            this.txtOgrAd.Size = new System.Drawing.Size(158, 22);
            this.txtOgrAd.TabIndex = 1;
            // 
            // OgrenciKayit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(838, 643);
            this.Controls.Add(this.txtOgrAra);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtOgrTC);
            this.Controls.Add(this.dgvOgrenciListesi);
            this.Controls.Add(this.btnOgrGuncelle);
            this.Controls.Add(this.btnOgrSil);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnOgrenciKaydet);
            this.Controls.Add(this.txtOgrSifre);
            this.Controls.Add(this.txtOgrKadi);
            this.Controls.Add(this.txtOgrSinif);
            this.Controls.Add(this.txtOgrBolum);
            this.Controls.Add(this.txtOgrSoyad);
            this.Controls.Add(this.txtOgrAd);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OgrenciKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Öğrenci Kayıt";
            this.Load += new System.EventHandler(this.OgrenciKayit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciListesi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtOgrAra;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtOgrTC;
        private System.Windows.Forms.DataGridView dgvOgrenciListesi;
        private System.Windows.Forms.Button btnOgrGuncelle;
        private System.Windows.Forms.Button btnOgrSil;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOgrenciKaydet;
        private System.Windows.Forms.TextBox txtOgrSifre;
        private System.Windows.Forms.TextBox txtOgrKadi;
        private System.Windows.Forms.TextBox txtOgrSinif;
        private System.Windows.Forms.TextBox txtOgrBolum;
        private System.Windows.Forms.TextBox txtOgrSoyad;
        private System.Windows.Forms.TextBox txtOgrAd;
    }
}