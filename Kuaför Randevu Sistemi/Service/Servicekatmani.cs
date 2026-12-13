using System;
using System.Collections.Generic;
using KuaforRandevu.Model;
using KuaforRandevu.Repository;
using KuaforRandevu.Validator;

namespace KuaforRandevu.Service
{
    public class MusteriService
    {
        private MusteriRepository repo = new MusteriRepository();
        private MusteriValidator validator = new MusteriValidator();

        public string Ekle(Musteri m)
        {
            string hata = validator.KontrolEt(m);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            repo.Ekle(m);
            return "";
        }

        public List<Musteri> Listele()
        {
            return repo.Listele();
        }

        public string Guncelle(Musteri m)
        {
            if (m.MusteriId <= 0)
                return "Guncellenecek musteriyi secin.";

            string hata = validator.KontrolEt(m);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            repo.Guncelle(m);
            return "";
        }

        public void Sil(int id)
        {
            repo.Sil(id);
        }
    }

    public class HizmetService
    {
        private HizmetRepository repo = new HizmetRepository();
        private HizmetValidator validator = new HizmetValidator();

        public string Ekle(Hizmet h)
        {
            string hata = validator.KontrolEt(h);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            repo.Ekle(h);
            return "";
        }

        public List<Hizmet> Listele()
        {
            return repo.Listele();
        }

        public string Guncelle(Hizmet h)
        {
            if (h.HizmetId <= 0)
                return "Guncellenecek hizmeti secin.";

            string hata = validator.KontrolEt(h);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            repo.Guncelle(h);
            return "";
        }

        public void Sil(int id)
        {
            repo.Sil(id);
        }
    }

    public class RandevuService
    {
        private RandevuRepository repo = new RandevuRepository();
        private RandevuValidator validator = new RandevuValidator();

        public string Ekle(Randevu r)
        {
            string hata = validator.KontrolEt(r);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            if (repo.TarihDoluMu(r.RandevuTarihi))
                return "Bu tarih ve saatte baska bir randevu var.";

            repo.Ekle(r);
            return "";
        }

        public List<Randevu> Listele()
        {
            return repo.Listele();
        }

        public string Guncelle(Randevu r)
        {
            if (r.RandevuId <= 0)
                return "Guncellenecek randevuyu secin.";

            string hata = validator.KontrolEt(r);
            if (!string.IsNullOrEmpty(hata))
                return hata;

            repo.Guncelle(r);
            return "";
        }

        public void Sil(int id)
        {
            repo.Sil(id);
        }
    }
}
