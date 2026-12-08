namespace AkilliEvSistemi.Models;

public class Lamba : Cihaz, IAyarlanabilir
{
    public override string Tur => "Lamba";
    public int Parlaklik { get; private set; } = 50;

    public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

    public bool Ayarla(int deger, out string mesaj)
    {
        if (!AcikMi)
        {
            mesaj = $"{Ad} kapalı. Parlaklığı ayarlamak için önce cihazı açın.";
            return false;
        }
        
        if (deger is < 1 or > 100)
        {
            mesaj = "Parlaklık 1 ile 100 arasında olmalıdır.";
            return false;
        }

        Parlaklik = deger;
        mesaj = $"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.";
        return true;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: %{Parlaklik}");
    }
}
