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
    public partial class OgrenciDersP : Form
    {
        public OgrenciDersP()
        {
            InitializeComponent();
        }

        private void OgrenciDersP_Load(object sender, EventArgs e)
        {
            try
            {
                                                string bolumGetirSorgu = $"SELECT Bolum FROM Ogrenciler WHERE Id = {KullaniciOturumu.Id}";
                DataTable dtOgr = Veri.Getir(bolumGetirSorgu);

                if (dtOgr != null && dtOgr.Rows.Count > 0)
                {
                    string ogrenciBolum = dtOgr.Rows[0]["Bolum"].ToString();

                                                            string sorgu = $@"SELECT DersAdi, Gun, BaslangicSaati, BitisSaati 
                              FROM DersProgrami 
                              WHERE Bolum = '{ogrenciBolum}'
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

                    DataTable dtProgram = Veri.Getir(sorgu);

                    if (dtProgram != null)
                    {
                        dgvDersProgramim.DataSource = dtProgram;

                                                dgvDersProgramim.Columns["DersAdi"].HeaderText = "Ders Adı";
                        dgvDersProgramim.Columns["Gun"].HeaderText = "Gün";
                        dgvDersProgramim.Columns["BaslangicSaati"].HeaderText = "Başlangıç";
                        dgvDersProgramim.Columns["BitisSaati"].HeaderText = "Bitiş";

                        dgvDersProgramim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvDersProgramim.ReadOnly = true;
                        dgvDersProgramim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    }
                }
                else
                {
                    MessageBox.Show("Öğrenci bilgileri bulunamadı!");
                }
            }
            catch (Exception ex)
            {
                                MessageBox.Show("Ders programı yüklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
