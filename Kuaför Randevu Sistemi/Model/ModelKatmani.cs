using System;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace KuaforRandevu.Model
{
    public class DbBaglanti
    {
        // Kendi MySQL sifreni Pwd= kismina yaz
        private static readonly string SunucuBaglanti =
            "Server=localhost;Uid=root;Pwd=1234;Charset=utf8mb4;";

        private static readonly string VeritabaniBaglanti =
            "Server=localhost;Database=KuaforDB;Uid=root;Pwd=1234;Charset=utf8mb4;";

        public static MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(VeritabaniBaglanti);
        }

        public static void VeritabaniniHazirla()
        {
            using (var conn = new MySqlConnection(SunucuBaglanti))
            {
                conn.Open();

                string sql = @"
                    CREATE DATABASE IF NOT EXISTS KuaforDB
                    CHARACTER SET utf8mb4
                    COLLATE utf8mb4_unicode_ci;

                    USE KuaforDB;

                    CREATE TABLE IF NOT EXISTS Musteriler (
                        MusteriId INT AUTO_INCREMENT PRIMARY KEY,
                        AdSoyad VARCHAR(100) NOT NULL,
                        Telefon VARCHAR(20) NOT NULL,
                        Notlar TEXT NULL,
                        OlusturmaTarihi DATETIME DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS Hizmetler (
                        HizmetId INT AUTO_INCREMENT PRIMARY KEY,
                        HizmetAdi VARCHAR(100) NOT NULL,
                        SureDakika INT NOT NULL,
                        Ucret DECIMAL(10, 2) NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Randevular (
                        RandevuId INT AUTO_INCREMENT PRIMARY KEY,
                        MusteriId INT NOT NULL,
                        HizmetId INT NOT NULL,
                        RandevuTarihi DATETIME NOT NULL,
                        Durum VARCHAR(30) NOT NULL DEFAULT 'Beklemede',
                        Aciklama VARCHAR(255) NULL,
                        CONSTRAINT FK_Randevu_Musteri FOREIGN KEY (MusteriId)
                            REFERENCES Musteriler(MusteriId) ON DELETE CASCADE,
                        CONSTRAINT FK_Randevu_Hizmet FOREIGN KEY (HizmetId)
                            REFERENCES Hizmetler(HizmetId) ON DELETE RESTRICT
                    );
                ";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }

    public class Musteri
    {
        public int MusteriId { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Notlar { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        public override string ToString()
        {
            return AdSoyad + " (" + Telefon + ")";
        }
    }

    public class Hizmet
    {
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; }
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }

        public override string ToString()
        {
            return HizmetAdi + " - " + SureDakika + " dk (" + Ucret.ToString("N2") + " TL)";
        }
    }

    public class Randevu
    {
        public int RandevuId { get; set; }
        public int MusteriId { get; set; }
        public int HizmetId { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string Durum { get; set; }
        public string Aciklama { get; set; }

        public string MusteriAdSoyad { get; set; }
        public string HizmetAdi { get; set; }
        public decimal HizmetUcret { get; set; }
    }
}