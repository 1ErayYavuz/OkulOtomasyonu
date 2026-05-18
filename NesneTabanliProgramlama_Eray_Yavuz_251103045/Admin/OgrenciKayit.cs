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
    public partial class OgrenciKayit : Form
    {
        public OgrenciKayit()
        {
            InitializeComponent();
        }

        void Listele()
        {
            string sorgu = "SELECT Id, TC, Ad, Soyad, Bolum, Sinif, KullaniciAdi, Sifre FROM Ogrenciler";
            dgvOgrenciListesi.DataSource = Veri.Getir(sorgu);
        }

        private void OgrenciKayit_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnOgrenciKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrTC.Text) || txtOgrTC.Text.Length != 11)
            {
                MessageBox.Show("Lütfen geçerli bir 11 haneli TC No giriniz!");
                return;
            }

            // KESİN ÇÖZÜM: Ogrenci sınıfının başına tam namespace yolunu ekledik, kırmızı çizgi hatası bitti.
            Models.Ogrenci ogr = new Models.Ogrenci(0, txtOgrTC.Text, txtOgrAd.Text, txtOgrSoyad.Text, txtOgrBolum.Text, txtOgrSinif.Text);

            if (ogr.VarMi())
            {
                MessageBox.Show("Bu TC numarasıyla zaten bir öğrenci kayıtlıdır!");
                return;
            }

            ogr.KullaniciAdi = txtOgrKadi.Text;
            ogr.Sifre = txtOgrSifre.Text;

            ogr.Ekle(); // Sınıf üzerinden veritabanına mermi gibi ekler
            MessageBox.Show("Öğrenci başarıyla eklendi!");
            Listele();
        }

        private void btnOgrGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciListesi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvOgrenciListesi.CurrentRow.Cells["Id"].Value);

                // KESİN ÇÖZÜM: Güncelleme yaparken de sınıfın tam yolunu belirttik.
                Models.Ogrenci ogr = new Models.Ogrenci(id, txtOgrTC.Text, txtOgrAd.Text, txtOgrSoyad.Text, txtOgrBolum.Text, txtOgrSinif.Text);

                ogr.KullaniciAdi = txtOgrKadi.Text;
                ogr.Sifre = txtOgrSifre.Text;

                ogr.Guncelle(); // Veritabanındaki verileri tıkır tıkır günceller

                MessageBox.Show("Öğrenci bilgileri güncellendi.");
                Listele();
            }
        }

        private void btnOgrSil_Click(object sender, EventArgs e)
        {
            if (dgvOgrenciListesi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvOgrenciListesi.CurrentRow.Cells["Id"].Value);

                // KESİN ÇÖZÜM: Silme işleminde de sınıf ismi hatası fixlendi.
                Models.Ogrenci ogr = new Models.Ogrenci(id, "", "", "", "", "");
                ogr.Sil(id);

                MessageBox.Show("Öğrenci sistemden temizlendi.");
                Listele();
            }
        }

        private void dgvOgrenciListesi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Hücre boşluğuna tıklamalarda patlamaması için >= 0 kontrolünü sağlama aldık
            if (e.RowIndex >= 0 && dgvOgrenciListesi.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dgvOgrenciListesi.Rows[e.RowIndex];

                // Veritabanında boş hücre olma ihtimaline karşı ?.ToString() koruması ekledik, çökme hatası bitti.
                txtOgrTC.Text = row.Cells["TC"].Value?.ToString() ?? "";
                txtOgrAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
                txtOgrSoyad.Text = row.Cells["Soyad"].Value?.ToString() ?? "";
                txtOgrBolum.Text = row.Cells["Bolum"].Value?.ToString() ?? "";
                txtOgrSinif.Text = row.Cells["Sinif"].Value?.ToString() ?? "";
                txtOgrKadi.Text = row.Cells["KullaniciAdi"].Value?.ToString() ?? "";
                txtOgrSifre.Text = row.Cells["Sifre"].Value?.ToString() ?? "";
            }
        }

        private void txtOgrAra_TextChanged(object sender, EventArgs e)
        {
            string aramaKriteri = txtOgrAra.Text;

            string sorgu = $@"SELECT Id, TC, Ad, Soyad, Bolum, Sinif, KullaniciAdi, Sifre 
                             FROM Ogrenciler 
                             WHERE Ad LIKE '%{aramaKriteri}%' OR TC LIKE '%{aramaKriteri}%'";

            dgvOgrenciListesi.DataSource = Veri.Getir(sorgu);
        }
    }
}