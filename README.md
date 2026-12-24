# Kargo Desi ve Ücret Takip Sistemi

BLI 1117 Programlama Temelleri proje taslağı. C# ve .NET 8 konsol uygulamasıdır. Gönderileri bellekte dizilerde tutar; gönderi oluşturma, listeleme, arama, ücret sıralama ve hasılat özeti sunar.

## Çalıştırma

Visual Studio'da `KargoDesiUcretTakip.sln` dosyasını açıp başlangıç projesi olarak `KargoDesiUcretTakip` projesini çalıştırın. .NET 8 SDK kuruluysa terminalde proje klasöründe `dotnet run --project src/KargoDesiUcretTakip` komutu da kullanılabilir.

## Hesaplama kabulleri

Ödev metni desi eşiklerini ve ücret tarifesini belirtmiyor. Bu örnekte eşikler 10 ve 30 desi; küçük/orta/büyük taban ücretler sırasıyla 60/90/130 TL; her aktarma bölgesi ek ücreti 8 TL alınmıştır. Ders sorumlusunun verdiği tarife varsa `Program.cs` içindeki sabitleri ve `DeterminePackage` eşiklerini ona göre değiştirin. Desi, `(en × boy × yükseklik) / 3000` formülüyle hesaplanır.

## Gereksinim eşlemesi

- `const` ücret ve kapasite değerleri; yerel ve metot kapsamındaki değişkenler.
- Menüde `switch`, ücret sınıfında `if/else`, kayıt gezmede `for` ve `foreach`.
- Gönderi ve ücret dizileri; ücret sıralamasında `Array.Sort` ile kayıtların birlikte taşınması.
- Boyut ve aktarma adedi girişinde `TryParse` ve tekrar isteme döngüsü.
- Takip kodu eşitliği ve alıcı adında `Contains` ile arama.
- Aktarma bölgeleri için taban koşullu `CalculateTransferFeeRecursive` metodu.
- Kayıtlar yalnızca program belleğinde tutulur; uygulama kapatılınca silinir.

## Teslim raporundaki boş bırakılan gerçek kanıtlar

Rapor şablonunda ekip üyeleri, gerçek sertifika doğrulama numaraları, GitHub depo/PR/commit bağlantıları, Visual Studio hata ayıklama ekran görüntüsü ve video bağlantısı için alanlar bırakılmıştır. Bunlar ekip tarafından kendi hesapları ve gerçek çalışmalarıyla tamamlanmalıdır. Her üyenin kendi hesabıyla en az iki anlamlı commit yapması gerekir; hazır kodu ekipçe inceleyip anlamlı bölümlere ayırın ve katkıları kendi commitlerinizde gösterin.

## Ekip iş akışı önerisi

1. Depo sahibinin herkese açık GitHub deposu açıp bu proje dosyalarını yüklemesi.
2. Diğer üyenin depoyu fork etmesi veya collaborator olarak ayrı branch açması.
3. Üyelerin kendi branch'lerinde inceledikleri/değiştirdikleri kod için en az iki ayrı, anlamlı commit oluşturması.
4. Fork kullanan üyenin pull request açması; ekipçe gözden geçirip birleştirilmesi.
5. Rapor ve video bağlantılarını yalnızca erişim izinleri doğrulandıktan sonra eklemeniz.

## Video akışı (5 dakika üst sınırı)

- 0:00–1:00: Problem, algoritma ve akış diyagramı.
- 1:00–3:30: IDE'de programı çalıştırma; geçersiz boyut girişi, kayıt, arama, sıralama ve özyinelemeli ücret hesabını gösterme.
- 3:30–5:00: Depo, branch/fork veya PR, commit geçmişi. Her ekip üyesi kendi bölümünü sesli anlatmalı.

Bu teslim paketi bir çalışma taslağıdır. Raporu Teams'e yüklemeden önce yönergedeki ekip ve kanıt alanlarını tamamlayın.
