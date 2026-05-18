namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgrenciForm
{
    partial class OgrenciDersP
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
            this.dgvDersProgramim = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersProgramim)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDersProgramim
            // 
            this.dgvDersProgramim.AllowUserToAddRows = false;
            this.dgvDersProgramim.AllowUserToDeleteRows = false;
            this.dgvDersProgramim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDersProgramim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDersProgramim.Location = new System.Drawing.Point(0, 0);
            this.dgvDersProgramim.Name = "dgvDersProgramim";
            this.dgvDersProgramim.ReadOnly = true;
            this.dgvDersProgramim.RowHeadersWidth = 51;
            this.dgvDersProgramim.RowTemplate.Height = 24;
            this.dgvDersProgramim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDersProgramim.Size = new System.Drawing.Size(800, 450);
            this.dgvDersProgramim.TabIndex = 0;
            // 
            // OgrenciDersP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvDersProgramim);
            this.Name = "OgrenciDersP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ders Programım";
            this.Load += new System.EventHandler(this.OgrenciDersP_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersProgramim)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDersProgramim;
    }
}