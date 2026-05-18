using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NesneTabanliProgramlama_Eray_Yavuz_251103045.OgrenciForm;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGirisYeni_Click(object sender, EventArgs e)
        {
                                    string sorgu = $@"SELECT * FROM Ogretmenler 
                              WHERE KullaniciAdi COLLATE Turkish_CS_AS = '{txtKullaniciAdi.Text}' 
                              AND Sifre COLLATE Turkish_CS_AS = '{txtSifre.Text}'";

            DataTable dt = Veri.Getir(sorgu);

            if (dt.Rows.Count > 0)
            {
                KullaniciOturumu.Id = Convert.ToInt32(dt.Rows[0]["Id"]);
                KullaniciOturumu.AdSoyad = dt.Rows[0]["Ad"].ToString() + " " + dt.Rows[0]["Soyad"].ToString();
                KullaniciOturumu.Yetki = dt.Rows[0]["Yetki"].ToString();

                string yetki = dt.Rows[0]["Yetki"].ToString();

                switch (yetki)
                {
                    case "Mudur":
                    case "Admin":
                        AdminPanel panel = new AdminPanel();
                        panel.Show();
                        break;
                    case "Ogretmen":
                        new OgretmenPanel().Show();
                        break;
                }
                this.Hide();
            }
            else
            {
                                string ogrSorgu = $@"SELECT * FROM Ogrenciler 
                                     WHERE KullaniciAdi COLLATE Turkish_CS_AS = '{txtKullaniciAdi.Text}' 
                                     AND Sifre COLLATE Turkish_CS_AS = '{txtSifre.Text}'";

                DataTable dtOgr = Veri.Getir(ogrSorgu);

                if (dtOgr.Rows.Count > 0)
                {
                                        KullaniciOturumu.Id = Convert.ToInt32(dtOgr.Rows[0]["Id"]);
                    KullaniciOturumu.AdSoyad = dtOgr.Rows[0]["Ad"].ToString() + " " + dtOgr.Rows[0]["Soyad"].ToString();
                    KullaniciOturumu.Yetki = "Ogrenci";

                    new OgrenciPanel().Show();
                    this.Hide();
                }
                else
                {
                                        MessageBox.Show("Giriş Bilgileri Hatalı! (Büyük/Küçük harfe dikkat edin)");
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}