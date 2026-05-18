using System;
using System.Data;
using System.Windows.Forms;
using OgretmenModel = NesneTabanliProgramlama_Eray_Yavuz_251103045.Models.Ogretmen;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin
{
    public partial class KullaniciYonetimi : Form
    {
        public KullaniciYonetimi()
        {
            InitializeComponent();
            Listele();
        }

        void Listele()
        {
                        string sorgu = "SELECT Id, TC, Ad, Soyad, Yetki, KullaniciAdi, Sifre FROM Ogretmenler WHERE Yetki IN ('Admin', 'Mudur')";
            dgvKullanicilar.DataSource = Veri.Getir(sorgu);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow != null)
            {
                DialogResult onay = MessageBox.Show("Bu kullanıcıyı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    int seciliId = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells["Id"].Value);

                                        OgretmenModel silinecek = new OgretmenModel(seciliId, "", "", "", "", "");
                    silinecek.Sil(seciliId);

                    MessageBox.Show("Kullanıcı sistemden temizlendi.");
                    Listele();
                    Temizle();
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek kullanıcıyı tablodan seçin!");
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
                        OgretmenModel yeniKullanici = new OgretmenModel(
                0,
                txtTC.Text,
                txtAd.Text,
                txtSoyad.Text,
                "Yönetim",
                cmbYetki.Text
            );

            yeniKullanici.KullaniciAdi = txtKadi.Text;
            yeniKullanici.Sifre = txtSifre.Text;

                        if (string.IsNullOrWhiteSpace(txtKadi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!");
                return;
            }

                        if (yeniKullanici.VarMi())
            {
                MessageBox.Show("Bu TC kimlik numarasına sahip bir kullanıcı zaten mevcut!");
                return;
            }

                        if (yeniKullanici.KullaniciAdiVarMi())
            {
                MessageBox.Show("Bu kullanıcı adı sistemde zaten tanımlı! Lütfen farklı bir kullanıcı adı belirleyin.");
                return;
            }

                        yeniKullanici.Ekle();
            MessageBox.Show($"{cmbYetki.Text} başarıyla eklendi!");
            Listele();

                        Temizle();
        }

        void Temizle()
        {
            txtTC.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            cmbYetki.SelectedIndex = -1;
            txtKadi.Clear();
            txtSifre.Clear();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow != null)
            {
                int seciliId = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells["Id"].Value);

                OgretmenModel guncelKullanici = new OgretmenModel(
                    seciliId,
                    txtTC.Text,
                    txtAd.Text,
                    txtSoyad.Text,
                    "Yönetim",
                    cmbYetki.Text
                );

                guncelKullanici.KullaniciAdi = txtKadi.Text;
                guncelKullanici.Sifre = txtSifre.Text;

                guncelKullanici.Guncelle();

                MessageBox.Show("Kullanıcı bilgileri başarıyla güncellendi!");
                Listele();
                Temizle();
            }
        }

        private void dgvKullanicilar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKullanicilar.Rows[e.RowIndex];

                txtTC.Text = row.Cells["TC"].Value?.ToString();
                txtAd.Text = row.Cells["Ad"].Value?.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value?.ToString();
                cmbYetki.Text = row.Cells["Yetki"].Value?.ToString();
                txtKadi.Text = row.Cells["KullaniciAdi"].Value?.ToString();
                txtSifre.Text = row.Cells["Sifre"].Value?.ToString();
            }
        }

        private void KullaniciYonetimi_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}