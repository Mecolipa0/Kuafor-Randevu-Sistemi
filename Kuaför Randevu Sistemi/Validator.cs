using KuaforRandevu.Model;

namespace KuaforRandevu.Validator
{
    public class MusteriValidator
    {
        public string KontrolEt(Musteri m)
        {
            if (string.IsNullOrEmpty(m.AdSoyad))
                return "Ad soyad bos birakilamaz.";
            if (string.IsNullOrEmpty(m.Telefon) || m.Telefon.Length < 10)
                return "Telefon numarasi en az 10 haneli olmalidir.";
            return "";
        }
    }

    public class HizmetValidator
    {
        public string KontrolEt(Hizmet h)
        {
            if (string.IsNullOrEmpty(h.HizmetAdi))
                return "Hizmet adi bos birakilamaz.";
            if (h.SureDakika <= 0)
                return "Sure 0 dan buyuk olmalidir.";
            if (h.Ucret <= 0)
                return "Ucret 0 dan buyuk olmalidir.";
            return "";
        }
    }

    public class RandevuValidator
    {
        public string KontrolEt(Randevu r)
        {
            if (r.MusteriId <= 0)
                return "Musteri secilmedi.";
            if (r.HizmetId <= 0)
                return "Hizmet secilmedi.";
            if (string.IsNullOrEmpty(r.Durum))
                return "Durum bos birakilamaz.";
            return "";
        }
    }
}