namespace AkilliEvSistemi.Models;

public class Lamba : Cihaz, IAyarlanabilir
{
    public override string Tur => "Lamba";
    public int Parlaklik { get; private set; } = 50;

    public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

    public void Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine($"{Ad} kapalı. Parlaklığı ayarlamak için önce cihazı açın.");
            return;
        }

        if (deger is < 1 or > 100)
        {
            Console.WriteLine("Parlaklık 1 ile 100 arasında olmalıdır.");
            return;
        }

        Parlaklik = deger;
        Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: %{Parlaklik}");
    }
}
