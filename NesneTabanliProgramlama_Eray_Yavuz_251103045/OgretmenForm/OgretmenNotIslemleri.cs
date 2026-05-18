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
    public partial class OgretmenNotIslemleri : Form
    {
        public OgretmenNotIslemleri()
        {
            InitializeComponent();
        }

        private void OgretmenNotIslemleri_Load(object sender, EventArgs e)
        {
            string sorgu = $"SELECT Id, DersAdi FROM DersProgrami WHERE OgretmenId = {KullaniciOturumu.Id}";
            DataTable dt = Veri.Getir(sorgu);

            if (dt != null && dt.Rows.Count > 0)
            {
                cmbDersler.DataSource = dt;
                cmbDersler.DisplayMember = "DersAdi"; cmbDersler.ValueMember = "Id";
                cmbDersler.SelectedIndex = -1;
            }
        }

        private void cmbDersler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDersler.SelectedIndex == -1 || cmbDersler.SelectedValue == null)
            {
                dgvOgrenciler.DataSource = null; return;
            }

            string seciliDersAdi = cmbDersler.Text;

            string sorgu = $@"SELECT O.Id, O.Ad, O.Soyad, N.Vize, N.Final 
                      FROM Ogrenciler O 
                      LEFT JOIN Notlar N ON O.Id = N.OgrenciId AND N.DersAdi = '{seciliDersAdi}'";

            dgvOgrenciler.DataSource = Veri.Getir(sorgu);
        }

        private void btnNotKaydet_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciler.CurrentRow == null || cmbDersler.SelectedIndex == -1) return;

            int ogrId = Convert.ToInt32(dgvOgrenciler.CurrentRow.Cells["Id"].Value);
            string dersAdi = cmbDersler.Text; int vize = int.Parse(txtVize.Text);
            int final = int.Parse(txtFinal.Text);

            string kontrol = $"SELECT COUNT(*) FROM Notlar WHERE OgrenciId={ogrId} AND DersAdi='{dersAdi}'";
            DataTable dt = Veri.Getir(kontrol);

            string asilSorgu;
            if (Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                asilSorgu = $"UPDATE Notlar SET Vize={vize}, Final={final} WHERE OgrenciId={ogrId} AND DersAdi='{dersAdi}'";
            }
            else
            {
                asilSorgu = $@"INSERT INTO Notlar (OgrenciId, OgretmenId, DersAdi, Vize, Final) 
                       VALUES ({ogrId}, {KullaniciOturumu.Id}, '{dersAdi}', {vize}, {final})";
            }

            Veri.Komut(asilSorgu);
            MessageBox.Show("Not başarıyla işlendi!");
            cmbDersler_SelectedIndexChanged(null, null);
        }

        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Satır geçerliyse içeri gir
            if (e.RowIndex >= 0 && dgvOgrenciler.CurrentRow != null)
            {
                try
                {
                    // Kod kalabalığını önlemek için satırı 'row' değişkenine atıyoruz
                    var row = dgvOgrenciler.CurrentRow;

                    // 1. Öğrenci Bilgilerini Al ve Birleştir
                    string ad = row.Cells["Ad"].Value?.ToString() ?? "";
                    string soyad = row.Cells["Soyad"].Value?.ToString() ?? "";
                    txtSeciliOgrenci.Text = $"{ad} {soyad}";

                    // 2. Notları Al (Veritabanında boşsa varsayılan "0" bas)
                    txtVize.Text = row.Cells["Vize"].Value?.ToString() ?? "0";
                    txtFinal.Text = row.Cells["Final"].Value?.ToString() ?? "0";

                    // 3. Matematiksel Hesaplama (Vize %40, Final %60)
                    double vize = Convert.ToDouble(txtVize.Text);
                    double final = Convert.ToDouble(txtFinal.Text);
                    double yüzlükOrtalama = (vize * 0.4) + (final * 0.6);

                    // 4. YENİ DOKUNUŞ: 100'lük ortalamayı 4.00'lük GNO sistemine çeviriyoruz
                    double gno = (yüzlükOrtalama * 4.0) / 100.0;

                    // 5. Ekrana 4.00 üzerinden virgülden sonra 2 basamak olarak yaz (Örn: 3.40)
                    lblOrtalama.Text = gno.ToString("N2");
                }
                catch (Exception )
                {
                   
                }
            }
        }
    }
}
