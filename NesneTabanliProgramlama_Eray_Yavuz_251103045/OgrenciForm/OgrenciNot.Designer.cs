namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgrenciForm
{
    partial class OgrenciNot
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgvNotlarim = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotlarim)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgvNotlarim);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 450);
            this.panel1.TabIndex = 0;
            // 
            // dgvNotlarim
            // 
            this.dgvNotlarim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotlarim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNotlarim.Location = new System.Drawing.Point(0, 0);
            this.dgvNotlarim.Name = "dgvNotlarim";
            this.dgvNotlarim.ReadOnly = true;
            this.dgvNotlarim.RowHeadersWidth = 51;
            this.dgvNotlarim.RowTemplate.Height = 24;
            this.dgvNotlarim.Size = new System.Drawing.Size(800, 450);
            this.dgvNotlarim.TabIndex = 1;
            // 
            // OgrenciNot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "OgrenciNot";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Notlarım";
            this.Load += new System.EventHandler(this.OgrenciNot_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotlarim)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvNotlarim;
    }
}