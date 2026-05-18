using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgretmenForm
{
    public partial class OgretmenDersIslemler : Form
    {
        public OgretmenDersIslemler()
        {
            InitializeComponent();
        }

        private void OgretmenDersIslemler_Load(object sender, EventArgs e)
        {
            try
            {
                                string sorgu = $@"SELECT DersAdi, Gun, BaslangicSaati, BitisSaati 
                          FROM DersProgrami 
                          WHERE OgretmenId = {KullaniciOturumu.Id} 
                          ORDER BY 
                            CASE 
                                WHEN Gun = 'Pazartesi' THEN 1
                                WHEN Gun = 'Salı' THEN 2
                                WHEN Gun = 'Çarşamba' THEN 3
                                WHEN Gun = 'Perşembe' THEN 4
                                WHEN Gun = 'Cuma' THEN 5
                                WHEN Gun = 'Cumartesi' THEN 6
                                WHEN Gun = 'Pazar' THEN 7
                                ELSE 8 
                            END ASC, 
                            BaslangicSaati ASC"; 
                DataTable dt = Veri.Getir(sorgu);

                if (dt != null)
                {
                    dgvDersProgrami.DataSource = dt;

                                        dgvDersProgrami.Columns["DersAdi"].HeaderText = "Dersin Adı";
                    dgvDersProgrami.Columns["Gun"].HeaderText = "Gün";
                    dgvDersProgrami.Columns["BaslangicSaati"].HeaderText = "Başlangıç";
                    dgvDersProgrami.Columns["BitisSaati"].HeaderText = "Bitiş";

                                        dgvDersProgrami.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                                        dgvDersProgrami.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDersProgrami.ReadOnly = true;                 }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ders programı sıralanırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
