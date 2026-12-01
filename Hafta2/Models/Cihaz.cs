namespace AkilliEvSistemi.Models;

public abstract class Cihaz
{
    public int Kimlik { get; }
    public string Ad { get; }
    public bool AcikMi { get; private set; }
    public abstract string Tur { get; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
        Console.WriteLine($"{Ad} cihazı açıldı.");
    }

    public void Kapat()
    {
        AcikMi = false;
        Console.WriteLine($"{Ad} cihazı kapatıldı.");
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Tür: {Tur}");
        Console.WriteLine($"Durum: {(AcikMi ? "Açık" : "Kapalı")}");
    }
}
