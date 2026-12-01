namespace AkilliEvSistemi.Models;

public class GuvenlikSistemi : Cihaz
{
    public override string Tur => "Güvenlik Sistemi";

    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad) { }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
    }
}
