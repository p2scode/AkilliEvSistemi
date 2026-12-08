namespace AkilliEvSistemi.Models;

public class Klima : Cihaz, IAyarlanabilir
{
    public override string Tur => "Klima";
    public int HedefSicaklik { get; private set; } = 24;

    public Klima(int kimlik, string ad) : base(kimlik, ad) { }

    public bool Ayarla(int deger, out string mesaj)
    {
        if (!AcikMi)
        {
            mesaj = $"{Ad} kapalı. Sıcaklığı ayarlamak için önce cihazı açın.";
            return false;
        }

        if (deger is < 16 or > 30)
        {
            mesaj = "Sıcaklık 16 ile 30 derece arasında olmalıdır.";
            return false;
        }

        HedefSicaklik = deger;
        mesaj = $"{Ad} sıcaklığı {HedefSicaklik} derece olarak ayarlandı.";
        return true;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef sıcaklık: {HedefSicaklik} °C");
    }
}
