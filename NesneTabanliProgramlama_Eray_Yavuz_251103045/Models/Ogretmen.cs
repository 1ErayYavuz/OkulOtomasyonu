using NesneTabanliProgramlama_Eray_Yavuz_251103045.Interfaces;
using System;
using System.Data;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Models
{
    public class Ogretmen : Kisi, IGelismişIslemler, IBilgiGoster
    {
        private int _id;
        private string _brans;
        private string _yetki;

        public int Id { get => _id; set => _id = value; }
        public string Brans { get => _brans; set => _brans = value; }
        public string Yetki { get => _yetki; set => _yetki = value; }

        public Ogretmen(int id, string tc, string ad, string soyad, string brans, string yetki)
        {
            this.Id = id;
            this.TC = tc;
            this.Ad = ad;
            this.Soyad = soyad;
            this.Brans = brans;
            this.Yetki = yetki;
        }

        public string BilgiGetir()
        {
            return $"Öğretmen: {this.Ad} {this.Soyad} - Branş: {this.Brans} ({this.Yetki})";
        }

        public void Ekle()
        {
            string sorgu = $@"INSERT INTO Ogretmenler (TC, Ad, Soyad, Brans, Yetki) 
                         VALUES ('{TC}', '{Ad}', '{Soyad}', '{Brans}', '{Yetki}')";
            Veri.Komut(sorgu);
        }

        public void Guncelle()
        {
            string sorgu;
            if (string.IsNullOrWhiteSpace(this.Sifre))
            {
                                sorgu = $"UPDATE Ogretmenler SET TC='{TC}', Ad='{Ad}', Soyad='{Soyad}', Brans='{Brans}', KullaniciAdi='{KullaniciAdi}' WHERE Id={Id}";
            }
            else
            {
                                sorgu = $"UPDATE Ogretmenler SET TC='{TC}', Ad='{Ad}', Soyad='{Soyad}', Brans='{Brans}', KullaniciAdi='{KullaniciAdi}', Sifre='{Sifre}' WHERE Id={Id}";
            }
            Veri.Komut(sorgu);
        }

        public void Sil()
        {
            Veri.Komut("DELETE FROM Ogretmenler WHERE Id = " + this.Id);
        }

        public void Sil(int id)
        {
            Veri.Komut("DELETE FROM Ogretmenler WHERE Id = " + id);
        }

        public void Listele()
        {
        }

        public void Ara(string kriter)
        {
        }

        public override string ToString()
        {
            return $"Sayın {Ad} {Soyad} [{Yetki}]";
        }

        public bool VarMi()        {
            string sorgu = $"SELECT COUNT(*) FROM Ogretmenler WHERE TC = '{this.TC}'";
            DataTable dt = Veri.Getir(sorgu);

            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                return true;             }
            return false;         }

        public bool KullaniciAdiVarMi()
        {
                        string sorgu = $"SELECT COUNT(*) FROM Ogretmenler WHERE KullaniciAdi = '{this.KullaniciAdi}'";
            System.Data.DataTable dt = Veri.Getir(sorgu);

                        return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0;
        }
    }
}