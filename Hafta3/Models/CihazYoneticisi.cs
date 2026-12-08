using AkilliEvSistemi.Models;

namespace AkilliEvSistemi.Services;

public class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar = [];
    private readonly IBildirimServisi _bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi;
    }

    public Cihaz? CihazBul(int kimlik)
    {
        return _cihazlar.Find(c => c.Kimlik == kimlik);
    }

    public void CihazEkle(Cihaz cihaz, bool bildirimGonder = true)
    {
        if (_cihazlar.Exists(c => c.Kimlik == cihaz.Kimlik))
        {
            Console.WriteLine("Bu kimlikte bir cihaz zaten mevcut.");
            return;
        }

        _cihazlar.Add(cihaz);
        if (bildirimGonder)
        {
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} sisteme eklendi.");
        }
    }

    public void CihazlariListele()
    {
        if (_cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayıtlı cihaz bulunmuyor.");
            return;
        }

        foreach (Cihaz cihaz in _cihazlar)
        {
            cihaz.BilgileriGoster();
            Console.WriteLine();
        }
    }

    public void CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz is null)
        {
            Console.WriteLine("Bu kimlikte bir cihaz bulunamadı.");
            return;
        }

        if (cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten açık.");
            return;
        }

        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz is null)
        {
            Console.WriteLine("Bu kimlikte bir cihaz bulunamadı.");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten kapalı.");
            return;
        }

        cihaz.Kapat();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
    }

    public void CihazAyarla(int kimlik, int deger)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz is null)
        {
            Console.WriteLine("Bu kimlikte bir cihaz bulunamadı.");
            return;
        }

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değil.");
            return;
        }

        // 1. yoldaki out string mesaj yapısını burada kullanıyoruz:
        if (ayarlanabilir.Ayarla(deger, out string mesaj))
        {
            _bildirimServisi.BildirimGonder(mesaj);
        }
        else
        {
            Console.WriteLine(mesaj);
        }
    }
}