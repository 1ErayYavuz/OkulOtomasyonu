using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgrenciForm
{
    public partial class OgrenciNot : Form
    {
        public OgrenciNot()
        {
            InitializeComponent();
        }

        private void OgrenciNot_Load(object sender, EventArgs e)
        {
            try
            {
                                                string sorgu = $@"SELECT DersAdi, Vize, Final, 
                  (Vize * 0.4 + Final * 0.6) as Ortalama,
                  CASE WHEN (Vize * 0.4 + Final * 0.6) >= 50 THEN 'GEÇTİ' ELSE 'KALDI' END as Durum
                  FROM Notlar 
                  WHERE OgrenciId = {KullaniciOturumu.Id}";

                DataTable dt = Veri.Getir(sorgu);

                if (dt != null)
                {
                    dgvNotlarim.DataSource = dt;

                                        dgvNotlarim.Columns["DersAdi"].HeaderText = "Dersin Adı";
                    dgvNotlarim.Columns["Vize"].HeaderText = "Vize Notu";
                    dgvNotlarim.Columns["Final"].HeaderText = "Final Notu";
                    dgvNotlarim.Columns["Ortalama"].HeaderText = "Ortalama";

                                        dgvNotlarim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                                        dgvNotlarim.Columns["Ortalama"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yüklenirken bir hata oluştu: " + ex.Message);
            }
        }
    }
}
