using NesneTabanliProgramlama_Eray_Yavuz_251103045.Interfaces;
using NesneTabanliProgramlama_Eray_Yavuz_251103045.Models;
using System;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Models
{
    public class Ogrenci : Kisi, IGelismişIslemler, IBilgiGoster
    {
        private int _id;
        private string _bolum;
        private string _sinif;

        public int Id { get => _id; set => _id = value; }
        public string Bolum { get => _bolum; set => _bolum = value; }
        public string Sinif { get => _sinif; set => _sinif = value; }


        public string BilgiGetir()
        {
            return $"Öğrenci: {this.Ad} {this.Soyad} - Bölüm: {this.Bolum}";
        }


        public Ogrenci(int id, string tc, string ad, string soyad, string bolum, string sinif)
        {
            this.Id = id;
            this.TC = tc; this.Ad = ad; this.Soyad = soyad; this.Bolum = bolum;
            this.Sinif = sinif;
        }

        public void Ekle()
        {
            string sorgu = $@"INSERT INTO Ogrenciler (TC, Ad, Soyad, Bolum, Sinif) 
                         VALUES ('{TC}', '{Ad}', '{Soyad}', '{Bolum}', '{Sinif}')";
            Veri.Komut(sorgu);
        }


        public void Sil()
        {
            Veri.Komut("DELETE FROM Ogrenciler WHERE Id = " + this.Id);
        }

        public void Sil(int id)
        {
            Veri.Komut("DELETE FROM Ogrenciler WHERE Id = " + id);
        }

        public void Guncelle()
        {
            // KANSA DİKKAT: Sorgunun içine Sinif='{Sinif}' ifadesini ekledik, artık tıkır tıkır güncelleyecek!
            string sorgu = $"UPDATE Ogrenciler SET TC='{TC}', Ad='{Ad}', Soyad='{Soyad}', Bolum='{Bolum}', Sinif='{Sinif}', KullaniciAdi='{KullaniciAdi}', Sifre='{Sifre}' WHERE Id={Id}";
            Veri.Komut(sorgu);
        }

        public void Listele()
        {
        }


        public void Ara(string kriter)
        {
            string sorgu = $@"SELECT Id, TC, Ad, Soyad, Bolum, Sinif, KullaniciAdi, Sifre 
                     FROM Ogrenciler 
                     WHERE Ad LIKE '%{kriter}%' OR TC LIKE '%{kriter}%'";

        }

        public bool VarMi()
        {
            string sorgu = $"SELECT COUNT(*) FROM Ogrenciler WHERE TC = '{this.TC}'";
            System.Data.DataTable dt = Veri.Getir(sorgu);

            if (dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                return true;
            }
            return false;
        }
    }
}