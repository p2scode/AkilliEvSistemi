# Akıllı Ev Cihazları Yönetim Sistemi - Hafta 2

Hafta 2 sürümü, Hafta 1'deki listeleme, cihaz ekleme ve açma/kapatma özelliklerini sürdürür. Ortak cihaz özellikleri soyut `Cihaz` sınıfında tutulur; `Lamba`, `Klima` ve `GuvenlikSistemi` bu sınıftan türetilir.

Lamba parlaklığı varsayılan olarak `%50`'dir ve `1-100` aralığında ayarlanabilir. Klima hedef sıcaklığı varsayılan olarak `24 °C`'dir ve `16-30 °C` aralığında ayarlanabilir. Lamba ile klima `IAyarlanabilir` arayüzünü uygular; güvenlik sistemi bu arayüzü uygulamaz. Yeni cihazlar kapalı başlar.

Projeyi çalıştırmak için bu klasörde `dotnet run` komutunu kullanın.
