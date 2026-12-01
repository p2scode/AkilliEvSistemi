namespace AkilliEvSistemi.Models;

public class Klima : Cihaz, IAyarlanabilir
{
    public override string Tur => "Klima";
    public int HedefSicaklik { get; private set; } = 24;

    public Klima(int kimlik, string ad) : base(kimlik, ad) { }

    public void Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine($"{Ad} kapalı. Sıcaklığı ayarlamak için önce cihazı açın.");
            return;
        }

        if (deger is < 16 or > 30)
        {
            Console.WriteLine("Sıcaklık 16 ile 30 °C arasında olmalıdır.");
            return;
        }

        HedefSicaklik = deger;
        Console.WriteLine($"{Ad} sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef sıcaklık: {HedefSicaklik} °C");
    }
}
