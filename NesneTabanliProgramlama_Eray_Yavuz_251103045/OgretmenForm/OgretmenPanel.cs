using NesneTabanliProgramlama_Eray_Yavuz_251103045.Models;
using NesneTabanliProgramlama_Eray_Yavuz_251103045.OgretmenForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045
{
    public partial class OgretmenPanel : Form
    {
        public OgretmenPanel()
        {
            InitializeComponent();
        }

        private void btnNotGiris_Click(object sender, EventArgs e)
        {
            OgretmenNotIslemleri OgretmenNotIslem = new OgretmenNotIslemleri();
            OgretmenNotIslem.ShowDialog();
        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            OgretmenProfil OgretmenPrf = new OgretmenProfil();
            OgretmenPrf.ShowDialog();
        }

        private void btnDersProgrami_Click(object sender, EventArgs e)
        {
            OgretmenDersIslemler OgretmenDers = new OgretmenDersIslemler();
            OgretmenDers.ShowDialog();
        }

        private void btnOgrenciListesi_Click(object sender, EventArgs e)
        {
            OgretmenOgrnList OgretmenList = new OgretmenOgrnList();
            OgretmenList.ShowDialog();
        }

        private void OgretmenPanel_Load(object sender, EventArgs e)
        {
            this.Text = "Öğretmen Paneli - " + KullaniciOturumu.AdSoyad;
            lblHosgeldin.Text = KullaniciOturumu.AdSoyad;

           
            lblToplamOgrenciDeger.Text = IstatistikYonetici.OgretmenOgrenciSayisiGetir(KullaniciOturumu.Id);
            lblBasariDeger.Text = IstatistikYonetici.OgretmenBasariOrtalamasiGetir(KullaniciOturumu.Id);
        }

        private void btnGuvenliC_Click(object sender, EventArgs e)
        {
                        DialogResult secim = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?", "Güvenli Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (secim == DialogResult.Yes)
            {
                                KullaniciOturumu.Id = 0;
                KullaniciOturumu.AdSoyad = "";
                KullaniciOturumu.Yetki = "";

                                Form1 loginForm = new Form1();
                loginForm.Show();

                                this.Close();
            }
        }
    }
}
