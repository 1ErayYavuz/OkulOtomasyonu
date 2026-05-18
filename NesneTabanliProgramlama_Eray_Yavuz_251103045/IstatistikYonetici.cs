using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace NesneTabanliProgramlama_Eray_Yavuz_251103045.Models
{
    // Fadime Hocanın istediği "Static Sınıf ve Static Metot" kuralı
    public static class IstatistikYonetici
    {
        // =================================================================
        // ADMIN PANELİ METOTLARI
        // =================================================================

        // Admin için tablodaki toplam kayıt sayısını getirir (Öğrenci, Öğretmen, Ders)
        public static string AdminToplamSayisiGetir(string tabloAdı)
        {
            try
            {
                string sorgu = $"SELECT COUNT(*) FROM {tabloAdı}";
                DataTable dt = Veri.Getir(sorgu);

                // En sade kontrol: Tablo boş değilse ve satır varsa veriyi dön
                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Admin Dashboard hatası: " + ex.Message);
            }
            return "0"; // Bir hata olursa veya tablo boşsa 0 döner
        }


        // =================================================================
        // ÖĞRENCİ PANELİ METOTLARI
        // =================================================================

        // Öğrencinin vize (%40) ve final (%60) genel ortalamasını hesaplar
        public static string OgrenciOrtalamasiGetir(int ogrenciId)
        {
            try
            {
                // Önce öğrencinin 100 üzerinden vize/final ortalamasını alıyoruz
                string sorgu = $@"SELECT AVG(Vize * 0.4 + Final * 0.6) 
                         FROM Notlar 
                         WHERE OgrenciId = {ogrenciId}";

                DataTable dt = Veri.Getir(sorgu);

                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    double yüzlükOrtalama = Convert.ToDouble(dt.Rows[0][0]);

                    // 100'lük sistemdeki notu 4.00'lük GNO sistemine çeviriyoruz
                    double gno = (yüzlükOrtalama * 4.0) / 100.0;

                    // Ekranda 4.00 üzerinden virgülden sonra 2 basamak olarak gösteriyoruz (Örn: 3.40)
                    return gno.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Öğrenci GNO hatası: " + ex.Message);
            }
            return "0.00"; // Notu yoksa GNO'su 0.00 gözükür
        }

        // Öğrencinin not aldığı toplam ders sayısını getirir
        public static string OgrenciDersSayisiGetir(int ogrenciId)
        {
            try
            {
                // Öğrencinin bölümünü bulup, o bölüme ait toplam ders sayısını DersProgrami tablosundan çekiyoruz
                string sorgu = $@"SELECT COUNT(*) FROM DersProgrami 
                         WHERE Bolum = (SELECT Bolum FROM Ogrenciler WHERE Id = {ogrenciId})";

                DataTable dt = Veri.Getir(sorgu);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Öğrenci Ders Sayısı hatası: " + ex.Message);
            }
            return "0";
        }


        // =================================================================
        // ÖĞRETMEN PANELİ METOTLARI
        // =================================================================

        // Öğretmenin sisteme girilmiş toplam ders sayısını getirir
        public static string OgretmenDersSayisiGetir(int ogretmenId)
        {
            try
            {
                // Hocanın ders verdiği bölümleri bulup, o bölümlerdeki toplam öğrenci sayısını saydırıyoruz
                string sorgu = $@"SELECT COUNT(*) FROM Ogrenciler 
                         WHERE Bolum IN (SELECT DISTINCT Bolum FROM DersProgrami WHERE OgretmenId = {ogretmenId})";

                DataTable dt = Veri.Getir(sorgu);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Öğretmen Öğrenci Sayısı hatası: " + ex.Message);
            }
            return "0";
        }

        // Öğretmenin sorumlu olduğu benzersiz (farklı) öğrenci sayısını getirir
        public static string OgretmenOgrenciSayisiGetir(int ogretmenId)
        {
            try
            {
                // Notlar tablosunu tamamen devre dışı bıraktık!
                // Hocanın ders verdiği bölümü bulup, Ogrenciler tablosundan o bölümdeki herkesi sayıyoruz.
                string sorgu = $@"SELECT COUNT(Id) FROM Ogrenciler 
                         WHERE Bolum = (SELECT TOP 1 Bolum FROM DersProgrami WHERE OgretmenId = {ogretmenId})";

                DataTable dt = Veri.Getir(sorgu);

                if (dt != null && dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Öğretmen Öğrenci Sayısı hatası: " + ex.Message);
            }
            return "0";
        }

        // Öğretmenin verdiği derslerdeki öğrencilerin genel başarı ortalamasını getirir
        public static string OgretmenBasariOrtalamasiGetir(int ogretmenId)
        {
            try
            {
                string sorgu = $@"SELECT AVG(Vize * 0.4 + Final * 0.6) FROM Notlar 
                         WHERE DersAdi IN (SELECT DersAdi FROM DersProgrami WHERE OgretmenId = {ogretmenId})";

                DataTable dt = Veri.Getir(sorgu);

                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    double ort = Convert.ToDouble(dt.Rows[0][0]);
                    // Başına % işareti koyarak mermi gibi yuvarlıyoruz (Örn: %85)
                    return "%" + Math.Round(ort).ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Öğretmen Başarı Ortalaması hatası: " + ex.Message);
            }
            return "%0";
        }
    }
}