using AkilliEvSistemi.Models;

List<Cihaz> cihazlar =
[
    new Lamba(1, "Lamba"),
    new Klima(2, "Klima"),
    new GuvenlikSistemi(3, "Güvenlik Sistemi")
];

while (true)
{
    Console.WriteLine("\nAkıllı Ev Cihazları Yönetim Sistemi - Hafta 2");
    Console.WriteLine("1. Cihazları Listele");
    Console.WriteLine("2. Yeni Cihaz Ekle");
    Console.WriteLine("3. Cihaz Aç");
    Console.WriteLine("4. Cihaz Kapat");
    Console.WriteLine("5. Lamba parlaklığı veya klima sıcaklığı ayarla");
    Console.WriteLine("0. Çıkış");
    Console.Write("Seçiminiz: ");

    string? giris = Console.ReadLine();
    if (giris is null) break;
    if (!int.TryParse(giris, out int secim))
    {
        Console.WriteLine("Geçersiz seçim. Lütfen bir sayı girin.");
        continue;
    }

    switch (secim)
    {
        case 1:
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
                Console.WriteLine();
            }
            break;

        case 2:
            Console.Write("Kimlik: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Geçersiz kimlik. Kimlik sayı olmalıdır.");
                break;
            }
            if (cihazlar.Exists(cihaz => cihaz.Kimlik == kimlik))
            {
                Console.WriteLine("Bu kimlikte bir cihaz zaten mevcut.");
                break;
            }

            Console.Write("Ad: ");
            string? ad = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Cihaz adı boş olamaz.");
                break;
            }

            Console.WriteLine("Tür seçin: 1=Lamba, 2=Klima, 3=Güvenlik Sistemi");
            Console.Write("Tür: ");
            if (!int.TryParse(Console.ReadLine(), out int turSecimi) || turSecimi is < 1 or > 3)
            {
                Console.WriteLine("Tür seçimi 1, 2 veya 3 olmalıdır.");
                break;
            }

            Cihaz yeniCihaz = turSecimi switch
            {
                1 => new Lamba(kimlik, ad),
                2 => new Klima(kimlik, ad),
                _ => new GuvenlikSistemi(kimlik, ad)
            };
            cihazlar.Add(yeniCihaz);
            Console.WriteLine("Cihaz başarıyla eklendi.");
            break;

        case 3:
        case 4:
            Console.Write("İşlem yapılacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int hedefKimlik))
            {
                Console.WriteLine("Geçersiz kimlik. Kimlik sayı olmalıdır.");
                break;
            }

            Cihaz? hedefCihaz = cihazlar.Find(cihaz => cihaz.Kimlik == hedefKimlik);
            if (hedefCihaz is null)
            {
                Console.WriteLine("Bu kimlikte bir cihaz bulunamadı.");
                break;
            }
            if (secim == 3) hedefCihaz.Ac();
            else hedefCihaz.Kapat();
            break;

        case 5:
            Console.Write("Ayarlanacak cihazın kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int ayarKimligi))
            {
                Console.WriteLine("Geçersiz kimlik. Kimlik sayı olmalıdır.");
                break;
            }

            Cihaz? ayarlanacakCihaz = cihazlar.Find(cihaz => cihaz.Kimlik == ayarKimligi);
            if (ayarlanacakCihaz is not IAyarlanabilir ayarlanabilir)
            {
                Console.WriteLine("Bu cihaz ayarlanabilir değil veya bulunamadı.");
                break;
            }
            if (!ayarlanacakCihaz.AcikMi)
            {
                Console.WriteLine("Cihaz kapalı. Ayarlama yapmadan önce cihazı açın.");
                break;
            }

            Console.Write(ayarlanacakCihaz is Lamba ? "Parlaklık (1-100): " : "Sıcaklık (16-30 °C): ");
            if (!int.TryParse(Console.ReadLine(), out int deger))
            {
                Console.WriteLine("Geçersiz değer. Bir tam sayı girin.");
                break;
            }
            ayarlanabilir.Ayarla(deger);
            break;

        case 0:
            Console.WriteLine("Programdan çıkılıyor.");
            return;

        default:
            Console.WriteLine("Geçersiz menü seçimi.");
            break;
    }
}
