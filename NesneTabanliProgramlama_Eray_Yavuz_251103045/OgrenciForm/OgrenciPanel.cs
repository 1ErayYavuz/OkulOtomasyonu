using NesneTabanliProgramlama_Eray_Yavuz_251103045.Admin;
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

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.OgrenciForm
{
    public partial class OgrenciPanel : Form
    {
        public OgrenciPanel()
        {
            InitializeComponent();
        }

        private void OgrenciPanel_Load(object sender, EventArgs e)
        {
            this.Text = "Öğrenci Paneli - " + KullaniciOturumu.AdSoyad;
            lblHosgeldin.Text = KullaniciOturumu.AdSoyad;


            lblOrtalamaDeger.Text = IstatistikYonetici.OgrenciOrtalamasiGetir(KullaniciOturumu.Id);
            lblDersSayisiDeger.Text = IstatistikYonetici.OgrenciDersSayisiGetir(KullaniciOturumu.Id);
        }

        private void btnProfil_Click(object sender, EventArgs e)
        {
            OgrenciProfil OP = new OgrenciProfil();
            OP.ShowDialog();
        }

        private void btnNot_Click(object sender, EventArgs e)
        {
            OgrenciNot ON = new OgrenciNot();
            ON.ShowDialog();
        }

        private void btnDersProgrami_Click(object sender, EventArgs e)
        {
            OgrenciDersP OD = new OgrenciDersP();
            OD.ShowDialog();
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
