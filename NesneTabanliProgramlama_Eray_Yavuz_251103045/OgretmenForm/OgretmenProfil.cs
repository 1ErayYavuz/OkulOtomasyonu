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
    public partial class OgretmenProfil : Form
    {
        public OgretmenProfil()
        {
            InitializeComponent();
        }

        private void OgretmenProfil_Load(object sender, EventArgs e)
        {
            try
            {
                                string sorgu = $"SELECT * FROM Ogretmenler WHERE Id = {KullaniciOturumu.Id}";
                DataTable dt = Veri.Getir(sorgu);

                if (dt != null && dt.Rows.Count > 0)
                {
                    txtAd.Text = dt.Rows[0]["Ad"].ToString();
                    txtSoyad.Text = dt.Rows[0]["Soyad"].ToString();
                    txtTC.Text = dt.Rows[0]["TC"].ToString();
                    txtBrans.Text = dt.Rows[0]["Brans"].ToString();
                    txtKullaniciAdi.Text = dt.Rows[0]["KullaniciAdi"].ToString();
                    txtSifre.Text = dt.Rows[0]["Sifre"].ToString();                 }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil bilgileri yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnSifreGuncelle_Click(object sender, EventArgs e)
        {
                        if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Şifre alanı boş bırakılamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

                        string yeniSifre = txtSifre.Text;
            string sorgu = $"UPDATE Ogretmenler SET Sifre = '{yeniSifre}' WHERE Id = {KullaniciOturumu.Id}";

            try
            {
                Veri.Komut(sorgu);
                MessageBox.Show("Şifreniz başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }
    }
}
