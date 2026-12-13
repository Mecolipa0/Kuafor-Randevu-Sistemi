using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using KuaforRandevu.Model;

namespace KuaforRandevu.Repository
{
    public class MusteriRepository
    {
        public void Ekle(Musteri m)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = "INSERT INTO Musteriler (AdSoyad, Telefon, Notlar) VALUES (@ad, @tel, @not)";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@ad", m.AdSoyad);
            komut.Parameters.AddWithValue("@tel", m.Telefon);
            komut.Parameters.AddWithValue("@not", m.Notlar ?? "");
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public List<Musteri> Listele()
        {
            List<Musteri> liste = new List<Musteri>();
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            MySqlCommand komut = new MySqlCommand("SELECT * FROM Musteriler", baglanti);
            MySqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                Musteri m = new Musteri();
                m.MusteriId = Convert.ToInt32(dr["MusteriId"]);
                m.AdSoyad = dr["AdSoyad"].ToString();
                m.Telefon = dr["Telefon"].ToString();
                m.Notlar = dr["Notlar"].ToString();
                m.OlusturmaTarihi = Convert.ToDateTime(dr["OlusturmaTarihi"]);
                liste.Add(m);
            }
            dr.Close();
            baglanti.Close();
            return liste;
        }

        public void Guncelle(Musteri m)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = "UPDATE Musteriler SET AdSoyad=@ad, Telefon=@tel, Notlar=@not WHERE MusteriId=@id";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@id", m.MusteriId);
            komut.Parameters.AddWithValue("@ad", m.AdSoyad);
            komut.Parameters.AddWithValue("@tel", m.Telefon);
            komut.Parameters.AddWithValue("@not", m.Notlar ?? "");
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public void Sil(int id)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            MySqlCommand komut = new MySqlCommand("DELETE FROM Musteriler WHERE MusteriId=@id", baglanti);
            komut.Parameters.AddWithValue("@id", id);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
    }

    public class HizmetRepository
    {
        public void Ekle(Hizmet h)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = "INSERT INTO Hizmetler (HizmetAdi, SureDakika, Ucret) VALUES (@ad, @sure, @ucret)";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@ad", h.HizmetAdi);
            komut.Parameters.AddWithValue("@sure", h.SureDakika);
            komut.Parameters.AddWithValue("@ucret", h.Ucret);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public List<Hizmet> Listele()
        {
            List<Hizmet> liste = new List<Hizmet>();
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            MySqlCommand komut = new MySqlCommand("SELECT * FROM Hizmetler", baglanti);
            MySqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                Hizmet h = new Hizmet();
                h.HizmetId = Convert.ToInt32(dr["HizmetId"]);
                h.HizmetAdi = dr["HizmetAdi"].ToString();
                h.SureDakika = Convert.ToInt32(dr["SureDakika"]);
                h.Ucret = Convert.ToDecimal(dr["Ucret"]);
                liste.Add(h);
            }
            dr.Close();
            baglanti.Close();
            return liste;
        }

        public void Guncelle(Hizmet h)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = "UPDATE Hizmetler SET HizmetAdi=@ad, SureDakika=@sure, Ucret=@ucret WHERE HizmetId=@id";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@id", h.HizmetId);
            komut.Parameters.AddWithValue("@ad", h.HizmetAdi);
            komut.Parameters.AddWithValue("@sure", h.SureDakika);
            komut.Parameters.AddWithValue("@ucret", h.Ucret);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public void Sil(int id)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            MySqlCommand komut = new MySqlCommand("DELETE FROM Hizmetler WHERE HizmetId=@id", baglanti);
            komut.Parameters.AddWithValue("@id", id);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
    }

    public class RandevuRepository
    {
        public void Ekle(Randevu r)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = "INSERT INTO Randevular (MusteriId, HizmetId, RandevuTarihi, Durum, Aciklama) VALUES (@mid, @hid, @tarih, @durum, @aciklama)";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@mid", r.MusteriId);
            komut.Parameters.AddWithValue("@hid", r.HizmetId);
            komut.Parameters.AddWithValue("@tarih", r.RandevuTarihi);
            komut.Parameters.AddWithValue("@durum", r.Durum);
            komut.Parameters.AddWithValue("@aciklama", r.Aciklama ?? "");
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public List<Randevu> Listele()
        {
            List<Randevu> liste = new List<Randevu>();
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = @"SELECT r.*, m.AdSoyad, h.HizmetAdi, h.Ucret
                             FROM Randevular r
                             INNER JOIN Musteriler m ON r.MusteriId = m.MusteriId
                             INNER JOIN Hizmetler h ON r.HizmetId = h.HizmetId";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            MySqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                Randevu r = new Randevu();
                r.RandevuId = Convert.ToInt32(dr["RandevuId"]);
                r.MusteriId = Convert.ToInt32(dr["MusteriId"]);
                r.HizmetId = Convert.ToInt32(dr["HizmetId"]);
                r.RandevuTarihi = Convert.ToDateTime(dr["RandevuTarihi"]);
                r.Durum = dr["Durum"].ToString();
                r.Aciklama = dr["Aciklama"].ToString();
                r.MusteriAdSoyad = dr["AdSoyad"].ToString();
                r.HizmetAdi = dr["HizmetAdi"].ToString();
                r.HizmetUcret = Convert.ToDecimal(dr["Ucret"]);
                liste.Add(r);
            }
            dr.Close();
            baglanti.Close();
            return liste;
        }

        public void Guncelle(Randevu r)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            string sorgu = "UPDATE Randevular SET MusteriId=@mid, HizmetId=@hid, RandevuTarihi=@tarih, Durum=@durum, Aciklama=@aciklama WHERE RandevuId=@id";
            MySqlCommand komut = new MySqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@id", r.RandevuId);
            komut.Parameters.AddWithValue("@mid", r.MusteriId);
            komut.Parameters.AddWithValue("@hid", r.HizmetId);
            komut.Parameters.AddWithValue("@tarih", r.RandevuTarihi);
            komut.Parameters.AddWithValue("@durum", r.Durum);
            komut.Parameters.AddWithValue("@aciklama", r.Aciklama ?? "");
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public void Sil(int id)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            MySqlCommand komut = new MySqlCommand("DELETE FROM Randevular WHERE RandevuId=@id", baglanti);
            komut.Parameters.AddWithValue("@id", id);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }

        public bool TarihDoluMu(DateTime tarih)
        {
            MySqlConnection baglanti = DbBaglanti.BaglantiAl();
            baglanti.Open();
            MySqlCommand komut = new MySqlCommand("SELECT COUNT(*) FROM Randevular WHERE RandevuTarihi=@tarih AND Durum != 'Iptal'", baglanti);
            komut.Parameters.AddWithValue("@tarih", tarih);
            int sayi = Convert.ToInt32(komut.ExecuteScalar());
            baglanti.Close();
            return sayi > 0;
        }
    }
}
