namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgretmenForm
{
    partial class OgretmenDersIslemler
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
            this.dgvDersProgrami = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersProgrami)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDersProgrami
            // 
            this.dgvDersProgrami.AllowUserToAddRows = false;
            this.dgvDersProgrami.AllowUserToDeleteRows = false;
            this.dgvDersProgrami.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDersProgrami.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDersProgrami.Location = new System.Drawing.Point(0, 0);
            this.dgvDersProgrami.Name = "dgvDersProgrami";
            this.dgvDersProgrami.ReadOnly = true;
            this.dgvDersProgrami.RowHeadersWidth = 51;
            this.dgvDersProgrami.RowTemplate.Height = 24;
            this.dgvDersProgrami.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDersProgrami.Size = new System.Drawing.Size(800, 450);
            this.dgvDersProgrami.TabIndex = 0;
            // 
            // OgretmenDersIslemler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvDersProgrami);
            this.Name = "OgretmenDersIslemler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ders Programım";
            this.Load += new System.EventHandler(this.OgretmenDersIslemler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersProgrami)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDersProgrami;
    }
}