namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin
{
    partial class DersIslemleri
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
            this.dgvDersProgrami = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSaatBitis = new System.Windows.Forms.TextBox();
            this.txtSaatBaslangic = new System.Windows.Forms.TextBox();
            this.txtDersAdi = new System.Windows.Forms.TextBox();
            this.btnDersAta = new System.Windows.Forms.Button();
            this.cmbGun = new System.Windows.Forms.ComboBox();
            this.cmbOgtrmSec = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersProgrami)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(601, 111);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(126, 36);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnOgrtmSil
            // 
            this.btnOgrtmSil.Location = new System.Drawing.Point(601, 152);
            this.btnOgrtmSil.Name = "btnOgrtmSil";
            this.btnOgrtmSil.Size = new System.Drawing.Size(126, 36);
            this.btnOgrtmSil.TabIndex = 7;
            this.btnOgrtmSil.Text = "Seçili Dersi Sil";
            this.btnOgrtmSil.UseVisualStyleBackColor = true;
            this.btnOgrtmSil.Click += new System.EventHandler(this.btnOgrtmSil_Click);
            // 
            // dgvDersProgrami
            // 
            this.dgvDersProgrami.AllowUserToAddRows = false;
            this.dgvDersProgrami.AllowUserToDeleteRows = false;
            this.dgvDersProgrami.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDersProgrami.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDersProgrami.Location = new System.Drawing.Point(36, 299);
            this.dgvDersProgrami.Name = "dgvDersProgrami";
            this.dgvDersProgrami.ReadOnly = true;
            this.dgvDersProgrami.RowHeadersWidth = 51;
            this.dgvDersProgrami.RowTemplate.Height = 24;
            this.dgvDersProgrami.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDersProgrami.Size = new System.Drawing.Size(819, 216);
            this.dgvDersProgrami.TabIndex = 8;
            this.dgvDersProgrami.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDersProgrami_CellClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(298, 216);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 20);
            this.label5.TabIndex = 27;
            this.label5.Text = "Ders Bitiş Saati:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(258, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(153, 20);
            this.label4.TabIndex = 26;
            this.label4.Text = "Ders Başlangıç Saati: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(343, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 20);
            this.label3.TabIndex = 25;
            this.label3.Text = "Gün Seç:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(336, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 20);
            this.label2.TabIndex = 24;
            this.label2.Text = "Ders Adı: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(298, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 23;
            this.label1.Text = "Öğretmen Seç: ";
            // 
            // txtSaatBitis
            // 
            this.txtSaatBitis.ForeColor = System.Drawing.Color.Black;
            this.txtSaatBitis.Location = new System.Drawing.Point(417, 216);
            this.txtSaatBitis.Name = "txtSaatBitis";
            this.txtSaatBitis.Size = new System.Drawing.Size(126, 22);
            this.txtSaatBitis.TabIndex = 4;
            // 
            // txtSaatBaslangic
            // 
            this.txtSaatBaslangic.ForeColor = System.Drawing.Color.Black;
            this.txtSaatBaslangic.Location = new System.Drawing.Point(417, 172);
            this.txtSaatBaslangic.Name = "txtSaatBaslangic";
            this.txtSaatBaslangic.Size = new System.Drawing.Size(126, 22);
            this.txtSaatBaslangic.TabIndex = 3;
            // 
            // txtDersAdi
            // 
            this.txtDersAdi.ForeColor = System.Drawing.Color.Black;
            this.txtDersAdi.Location = new System.Drawing.Point(417, 82);
            this.txtDersAdi.Name = "txtDersAdi";
            this.txtDersAdi.Size = new System.Drawing.Size(126, 22);
            this.txtDersAdi.TabIndex = 1;
            // 
            // btnDersAta
            // 
            this.btnDersAta.Location = new System.Drawing.Point(601, 68);
            this.btnDersAta.Name = "btnDersAta";
            this.btnDersAta.Size = new System.Drawing.Size(126, 36);
            this.btnDersAta.TabIndex = 5;
            this.btnDersAta.Text = "KAYDET";
            this.btnDersAta.UseVisualStyleBackColor = true;
            this.btnDersAta.Click += new System.EventHandler(this.btnDersAta_Click);
            // 
            // cmbGun
            // 
            this.cmbGun.ForeColor = System.Drawing.Color.Black;
            this.cmbGun.FormattingEnabled = true;
            this.cmbGun.Items.AddRange(new object[] {
            "Pazartesi",
            "Salı",
            "Çarşamba",
            "Perşembe",
            "Cuma"});
            this.cmbGun.Location = new System.Drawing.Point(417, 126);
            this.cmbGun.Name = "cmbGun";
            this.cmbGun.Size = new System.Drawing.Size(126, 24);
            this.cmbGun.TabIndex = 2;
            // 
            // cmbOgtrmSec
            // 
            this.cmbOgtrmSec.ForeColor = System.Drawing.Color.Black;
            this.cmbOgtrmSec.FormattingEnabled = true;
            this.cmbOgtrmSec.Location = new System.Drawing.Point(417, 36);
            this.cmbOgtrmSec.Name = "cmbOgtrmSec";
            this.cmbOgtrmSec.Size = new System.Drawing.Size(126, 24);
            this.cmbOgtrmSec.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(349, 251);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(251, 20);
            this.label6.TabIndex = 31;
            this.label6.Text = "Lütfen saati 00:00 cinsinden yazınız.";
            // 
            // DersIslemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(890, 549);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnOgrtmSil);
            this.Controls.Add(this.dgvDersProgrami);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSaatBitis);
            this.Controls.Add(this.txtSaatBaslangic);
            this.Controls.Add(this.txtDersAdi);
            this.Controls.Add(this.btnDersAta);
            this.Controls.Add(this.cmbGun);
            this.Controls.Add(this.cmbOgtrmSec);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DersIslemleri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ders İşlemleri";
            this.Load += new System.EventHandler(this.DersIslemleri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersProgrami)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnOgrtmSil;
        private System.Windows.Forms.DataGridView dgvDersProgrami;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSaatBitis;
        private System.Windows.Forms.TextBox txtSaatBaslangic;
        private System.Windows.Forms.TextBox txtDersAdi;
        private System.Windows.Forms.Button btnDersAta;
        private System.Windows.Forms.ComboBox cmbGun;
        private System.Windows.Forms.ComboBox cmbOgtrmSec;
        private System.Windows.Forms.Label label6;
    }
}