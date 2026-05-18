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
    public partial class OgrenciProfil : Form
    {
        public OgrenciProfil()
        {
            InitializeComponent();
        }

        private void OgrenciProfil_Load(object sender, EventArgs e)
        {
                        string sorgu = $"SELECT * FROM Ogrenciler WHERE Id = {KullaniciOturumu.Id}";
            DataTable dt = Veri.Getir(sorgu);

            if (dt.Rows.Count > 0)
            {
                txtAd.Text = dt.Rows[0]["Ad"].ToString();
                txtSoyad.Text = dt.Rows[0]["Soyad"].ToString();
                txtTC.Text = dt.Rows[0]["TC"].ToString();
                txtBolum.Text = dt.Rows[0]["Bolum"].ToString();
                txtKullaniciAdi.Text = dt.Rows[0]["KullaniciAdi"].ToString();
                txtSifre.Text = dt.Rows[0]["Sifre"].ToString();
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
            string sorgu = $"UPDATE Ogrenciler SET Sifre = '{yeniSifre}' WHERE Id = {KullaniciOturumu.Id}";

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

