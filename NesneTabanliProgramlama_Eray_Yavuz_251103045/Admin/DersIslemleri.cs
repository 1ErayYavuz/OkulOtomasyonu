using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin
{
    public partial class DersIslemleri : Form
    {
        public DersIslemleri()
        {
            InitializeComponent();
        }

        private void DersIslemleri_Load(object sender, EventArgs e)
        {
            OgretmenleriGetir();
            ProgramiListele();
                        string sorgu = "SELECT Id, (Ad + ' ' + Soyad) AS Isim FROM Ogretmenler WHERE Yetki='Ogretmen'";
            DataTable dt = Veri.Getir(sorgu);

            cmbOgtrmSec.DataSource = dt;
            cmbOgtrmSec.DisplayMember = "Isim";             cmbOgtrmSec.ValueMember = "Id";             }

        void OgretmenleriGetir()
        {
                        string sorgu = "SELECT Id, (Ad + ' ' + Soyad) AS Isim FROM Ogretmenler WHERE Yetki='Ogretmen'";
            DataTable dt = Veri.Getir(sorgu);
            cmbOgtrmSec.DataSource = dt;
            cmbOgtrmSec.DisplayMember = "Isim";
            cmbOgtrmSec.ValueMember = "Id";
        }

        void ProgramiListele()
        {
            string sorgu = @"SELECT d.Id, (o.Ad + ' ' + o.Soyad) AS [Öğretmen], 
                     d.DersAdi AS [Ders], d.Gun AS [Gün], 
                     d.BaslangicSaati AS [Başlangıç], d.BitisSaati AS [Bitiş]
                     FROM DersProgrami d
                     INNER JOIN Ogretmenler o ON d.OgretmenId = o.Id";

            dgvDersProgrami.DataSource = Veri.Getir(sorgu);
        }

        private void btnDersAta_Click(object sender, EventArgs e)
        {
            int seciliOgrtmId = Convert.ToInt32(cmbOgtrmSec.SelectedValue);

            string sorgu = $@"INSERT INTO DersProgrami (OgretmenId, DersAdi, Gun, BaslangicSaati, BitisSaati) 
                     VALUES ({seciliOgrtmId}, '{txtDersAdi.Text}', '{cmbGun.Text}', '{txtSaatBaslangic.Text}', '{txtSaatBitis.Text}')";

            Veri.Komut(sorgu);
            MessageBox.Show("Ders başarıyla programa eklendi!");

            ProgramiListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvDersProgrami.SelectedRows.Count > 0)
            {
                int dersId = Convert.ToInt32(dgvDersProgrami.CurrentRow.Cells["Id"].Value);
                int yeniOgrtmId = Convert.ToInt32(cmbOgtrmSec.SelectedValue);

                string sorgu = $@"UPDATE DersProgrami SET 
                         OgretmenId = {yeniOgrtmId}, 
                         DersAdi = '{txtDersAdi.Text}', 
                         Gun = '{cmbGun.Text}', 
                         BaslangicSaati = '{txtSaatBaslangic.Text}', 
                         BitisSaati = '{txtSaatBitis.Text}' 
                         WHERE Id = {dersId}";

                Veri.Komut(sorgu);
                MessageBox.Show("Ders programı güncellendi!");
                ProgramiListele();
            }
        }

        private void dgvDersProgrami_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDersProgrami.CurrentRow != null)
            {
                                cmbOgtrmSec.Text = dgvDersProgrami.CurrentRow.Cells["Öğretmen"].Value.ToString();

                                txtDersAdi.Text = dgvDersProgrami.CurrentRow.Cells["Ders"].Value.ToString();
                cmbGun.Text = dgvDersProgrami.CurrentRow.Cells["Gün"].Value.ToString();
                txtSaatBaslangic.Text = dgvDersProgrami.CurrentRow.Cells["Başlangıç"].Value.ToString();
                txtSaatBitis.Text = dgvDersProgrami.CurrentRow.Cells["Bitiş"].Value.ToString();
            }
        }

        private void btnOgrtmSil_Click(object sender, EventArgs e)
        {
            if (dgvDersProgrami.SelectedRows.Count > 0)
            {
                int dersId = Convert.ToInt32(dgvDersProgrami.CurrentRow.Cells["Id"].Value);

                string sorgu = $"DELETE FROM DersProgrami WHERE Id = {dersId}";
                Veri.Komut(sorgu);

                MessageBox.Show("Ders programdan kaldırıldı.");
                ProgramiListele();             }
        }
    }
}
