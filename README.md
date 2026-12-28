# Kargo Desi ve Ücret Takip Sistemi

**BLI 1117 Programlama Temelleri** dersi kapsamında ekip olarak geliştirilen C# ve .NET 8 konsol uygulamasıdır. Gönderileri bellekte dizilerde tutarak kayıt oluşturma, listeleme, arama, ücret sıralama ve hasılat özeti işlemlerini gerçekleştirir.

## Ders ve Proje Bilgileri

- **Üniversite / MYO:** Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu
- **Bölüm / Program:** Bilgisayar Teknolojileri Bölümü — Bilgisayar Programcılığı Programı
- **Dönem:** 2026–2027 Güz Yarıyılı
- **Ders:** BLI 1117 Programlama Temelleri
- **Ders Sorumlusu:** Öğr. Grv. Dr. Murat Albayrak
- **Depo Bağlantısı:** https://github.com/nafilcan/KargoDesiUcretTakip

## Ekip Üyeleri ve Görev Dağılımı

- **Nafilcan Ordu** (`@nafilcan`) — Depo Sahibi 
- **2. Zarife Gül Kaya** (`@Zarifegulkaya`)
- **3. Cemre Öğüt** (`@cemre1905`) 

> Ekip çalışmaları ayrı branch veya fork üzerinden yürütülerek Pull Request (PR) ile `main` dalına birleştirilir.

## Uygulama Özellikleri

- Yeni gönderi kaydı oluşturma ve bellekte dizilerde saklama
- Boyut ve aktarma bölgesi girişlerinde geçersiz/negatif değere karşı döngüsel doğrulama
- Tüm gönderileri listeleme ve hasılat özeti görüntüleme
- Takip numarası (tam eşleşme) ve alıcı adına (`Contains`) göre arama
- Gönderileri toplam ücrete göre sıralama
- Aktarma bölgesi sayısına göre öz yinelemeli (recursive) ek ücret hesaplama

## Hesaplama Kuralları ve Örnek

- **Desi formülü:** `(En × Boy × Yükseklik) / 3000` (cm cinsinden)
- **Paket sınıfları ve taban ücretler (`DeterminePackage` — `if/else`):**
  - Küçük (≤ 10 desi): 60 TL
  - Orta (> 10 ve ≤ 30 desi): 90 TL
  - Büyük (> 30 desi): 130 TL
- **Aktarma ek ücreti:** Her aktarma bölgesi için 8 TL (`CalculateTransferFeeRecursive` metodu ile hesaplanır)

**Örnek hesaplama:** `40 × 30 × 50 cm` ölçülerinde ve `2` aktarma bölgeli bir kargo:
- Desi: `(40 × 30 × 50) / 3000 = 20 desi` → **Orta** paket (`90 TL`)
- Aktarma ek ücreti: `2 × 8 = 16 TL`
- Toplam ücret: `90 + 16 = 106 TL`

## Teknik Gereksinim Eşlemesi

- **Sabitler ve değişken kapsamı:** `const` ücret/kapasite değerleri; yerel ve metot kapsamındaki değişkenler
- **Karar ve döngü yapıları:** Menüde `switch`, paket sınıfında `if/else`, kayıt listeleme ve taramada `for` / `foreach`
- **Giriş doğrulama:** Sayısal boyut ve aktarma adedi girişlerinde `TryParse` ile tekrar isteme döngüsü
- **Diziler ve sıralama:** Gönderi ve ücret dizilerinin `Array.Sort` ile birlikte taşınarak sıralanması
- **String işlemleri:** Takip kodu eşitliği ve alıcı adında `Contains` ile arama
- **Öz yineleme (Recursion):** Aktarma bölgeleri için taban koşullu `CalculateTransferFeeRecursive` metodu
- **Veri saklama:** Kayıtlar yalnızca program belleğinde tutulur; uygulama kapatıldığında silinir

## Proje Yapısı

```text
KargoDesiUcretTakip/
├── KargoDesiUcretTakip.sln
├── src/
│   └── KargoDesiUcretTakip/
│       └── Program.cs          # Uygulama kaynak kodu
├── AkisDiyagrami.svg           # Algoritma akış şeması
├── .gitignore
└── README.md
```

## Akış Diyagramı

![Akış Diyagramı](AkisDiyagrami.svg)

## Kurulum ve Çalıştırma

**Gereksinimler:** .NET 8 SDK (veya Visual Studio 2022)

1. Depoyu bilgisayarınıza indirin:
   ```bash
   git clone [https://github.com/nafilcan/KargoDesiUcretTakip.git](https://github.com/nafilcan/KargoDesiUcretTakip.git)
   cd KargoDesiUcretTakip
   ```
2. **Visual Studio ile:** `KargoDesiUcretTakip.sln` dosyasını açın, başlangıç projesi olarak `KargoDesiUcretTakip` seçiliyken `F5` ile çalıştırın.
3. **Terminal ile:**
   ```bash
   dotnet run --project src/KargoDesiUcretTakip
   ```
-ucret siralama (Array.Sort) ve hasılat özeti kontrol edildi
-ozyinelemeli aktarma ek ücreti hesabı ve README dosyasına eklendi.
-girdi dogrulama ve gecersiz deger dokumante edildi.
-gonderi listeleme ve takıp no / alici arama modulu aciklamasi eklendi.
