using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OgretmenSinifi = NesneTabanliProgramlama_Eray_Yavuz_251103045.Models.Ogretmen;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin
{
    public partial class OgretmenKayit : Form
    {
        public OgretmenKayit()
        {
            InitializeComponent();
            Listele();
        }

        public void Listele()
        {
            string sorgu;
            if (KullaniciOturumu.Yetki == "Admin")
            {
                                sorgu = "SELECT Id, TC, Ad, Soyad, Brans, KullaniciAdi, Sifre FROM Ogretmenler WHERE Yetki='Ogretmen'";
            }
            else
            {
                                sorgu = "SELECT Id, TC, Ad, Soyad, Brans, KullaniciAdi FROM Ogretmenler WHERE Yetki='Ogretmen'";
            }
            dgvOgrtmListesi.DataSource = Veri.Getir(sorgu);
        }

        private void btnOgretmenKaydet_Click(object sender, EventArgs e)
        {
                        OgretmenSinifi ogrtm = new OgretmenSinifi(
                0,
                txtOgrtmTC.Text,
                txtOgrtmAd.Text,
                txtOgrtmSoyad.Text,
                txtOgrtmBrans.Text,
                "Ogretmen"
            );

                        if (txtOgrtmTC.Text.Length != 11)
            {
                MessageBox.Show("TC Kimlik No 11 haneli olmalıdır!");
                return;
            }

                        if (ogrtm.VarMi())
            {
                MessageBox.Show("Bu TC Kimlik numarasına sahip bir öğretmen zaten kayıtlı!");
                return;             }

                        ogrtm.KullaniciAdi = txtOgrtmKadi.Text;
            ogrtm.Sifre = txtOgrtmSifre.Text;

            ogrtm.Ekle();
            MessageBox.Show("Öğretmen başarıyla kaydedildi!");
            Listele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOgrtmListesi.CurrentRow != null)
            {
                int seciliId = Convert.ToInt32(dgvOgrtmListesi.CurrentRow.Cells["Id"].Value);

                                OgretmenSinifi ogrtm = new OgretmenSinifi(
                    seciliId,
                    txtOgrtmTC.Text,
                    txtOgrtmAd.Text,
                    txtOgrtmSoyad.Text,
                    txtOgrtmBrans.Text,
                    "Ogretmen"
                );

                ogrtm.KullaniciAdi = txtOgrtmKadi.Text;

                                if (KullaniciOturumu.Yetki == "Mudur")
                {
                                                                                if (string.IsNullOrWhiteSpace(txtOgrtmSifre.Text))
                    {
                        ogrtm.Sifre = "";
                    }
                    else
                    {
                                                ogrtm.Sifre = txtOgrtmSifre.Text;
                    }
                }
                else                 {
                    ogrtm.Sifre = txtOgrtmSifre.Text;
                }

                ogrtm.Guncelle();
                MessageBox.Show("Öğretmen bilgileri başarıyla güncellendi!");
                Listele();
            }
        }

        private void btnOgrtmSil_Click(object sender, EventArgs e)
        {
            if (dgvOgrtmListesi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvOgrtmListesi.CurrentRow.Cells["Id"].Value);

                                OgretmenSinifi ogrtm = new OgretmenSinifi(id, "", "", "", "", "");
                ogrtm.Sil(id);

                MessageBox.Show("Öğretmen sistemden silindi.");
                Listele();
            }
        }

        private void dgvOgrtmListesi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvOgrtmListesi.CurrentRow != null)
            {
                txtOgrtmTC.Text = dgvOgrtmListesi.CurrentRow.Cells["TC"].Value.ToString();
                txtOgrtmAd.Text = dgvOgrtmListesi.CurrentRow.Cells["Ad"].Value.ToString();
                txtOgrtmSoyad.Text = dgvOgrtmListesi.CurrentRow.Cells["Soyad"].Value.ToString();
                txtOgrtmBrans.Text = dgvOgrtmListesi.CurrentRow.Cells["Brans"].Value.ToString();
                txtOgrtmKadi.Text = dgvOgrtmListesi.CurrentRow.Cells["KullaniciAdi"].Value.ToString();

                                if (KullaniciOturumu.Yetki == "Admin")
                {
                                        if (dgvOgrtmListesi.Columns.Contains("Sifre"))
                        txtOgrtmSifre.Text = dgvOgrtmListesi.CurrentRow.Cells["Sifre"].Value.ToString();
                }
                else
                {
                                        txtOgrtmSifre.Text = "";
                }
            }
        }

        private void OgretmenKayit_Load(object sender, EventArgs e)
        {
            lblBilgi.Visible = false;
                        if (KullaniciOturumu.Yetki == "Mudur")
            {
                                txtOgrtmSifre.Visible = true;
                txtOgrtmKadi.Visible = true;
                lblSifre.Visible = true;
                lblKad.Visible = true;
                lblBilgi.Visible = true;

                                txtOgrtmKadi.Enabled = true;
            }
            Listele();
        }
    }
}
