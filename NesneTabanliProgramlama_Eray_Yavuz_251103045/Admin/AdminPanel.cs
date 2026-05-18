using NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin;
using NesneTabanliProgramlama_Eray_Yavuz_251103045.Models;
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
    public partial class AdminPanel : Form
    {
        public AdminPanel()
        {
            InitializeComponent();
        }





        private void AdminPanel_Load(object sender, EventArgs e)
        {

            if (KullaniciOturumu.Yetki == "Mudur")
            {
                btnKullaniciYonetimi.Visible = false;
                lblYntm.Visible = false;

                this.Text = "Müdür Yönetim Paneli - " + KullaniciOturumu.AdSoyad;
                lblHosgeldin.Text = "Hoş Geldiniz Sayın Müdürümüz " + KullaniciOturumu.AdSoyad;
            }
            else
            {
                this.Text = "Sistem Yönetim Paneli (Admin)";
            }


            lblHosgeldin.Text = KullaniciOturumu.AdSoyad;



            lblToplamOgrenci.Text = IstatistikYonetici.AdminToplamSayisiGetir("Ogrenciler");
            lblToplamOgretmen.Text = IstatistikYonetici.AdminToplamSayisiGetir("Ogretmenler");
            lblToplamDers.Text = IstatistikYonetici.AdminToplamSayisiGetir("DersProgrami");

        }
        private void btnOgretmen_Click(object sender, EventArgs e)
        {
            OgretmenKayit OgrtmK = new OgretmenKayit();
            OgrtmK.ShowDialog();
        }

        private void btnMenuOgrenci_Click(object sender, EventArgs e)
        {
            OgrenciKayit OK = new OgrenciKayit();
            OK.ShowDialog();
        }

        private void btnMenuDers_Click(object sender, EventArgs e)
        {
            DersIslemleri DI = new DersIslemleri();
            DI.ShowDialog();
        }

        

        private void btnKullaniciYonetimi_Click(object sender, EventArgs e)
        {
            if (KullaniciOturumu.Yetki == "Admin")
            {
                NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin.KullaniciYonetimi frm = new NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin.KullaniciYonetimi();
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show($"Yetkiniz yetersiz! Mevcut yetki: {KullaniciOturumu.Yetki}");
            }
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
