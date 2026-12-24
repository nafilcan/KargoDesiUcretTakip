using System.Globalization;
using System.Text;

namespace KargoDesiUcretTakip;

internal static class Program
{
    private const int Capacity = 100;
    private const decimal SmallPackageRate = 60m;
    private const decimal MediumPackageRate = 90m;
    private const decimal LargePackageRate = 130m;
    private const decimal TransferRate = 8m;
    private const decimal SmallDesiLimit = 10m;
    private const decimal MediumDesiLimit = 30m;

    // Kayıtlar ve sıralama anahtarları bellekteki dizilerde saklanır.
    private static readonly Shipment?[] Shipments = new Shipment?[Capacity];
    private static readonly decimal[] Fees = new decimal[Capacity];
    private static int shipmentCount;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool isRunning = true;

        while (isRunning)
        {
            PrintMenu();
            string choice = Console.ReadLine()?.Trim() ?? string.Empty;

            switch (choice)
            {
                case "1": AddShipment(); break;
                case "2": ListShipments(); break;
                case "3": SearchShipments(); break;
                case "4": SortAndListByFee(); break;
                case "5": ShowRevenueSummary(); break;
                case "0": isRunning = false; break;
                default: Console.WriteLine("Geçersiz seçim. Menüden 0–5 arasında bir seçenek girin."); break;
            }

            if (isRunning)
            {
                Console.WriteLine("\nDevam etmek için Enter tuşuna basın.");
                Console.ReadLine();
            }
        }

        Console.WriteLine("Program kapatıldı.");
    }

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("=== KARGO DESİ VE ÜCRET TAKİP SİSTEMİ ===");
        Console.WriteLine("1. Yeni gönderi ekle");
        Console.WriteLine("2. Gönderileri listele");
        Console.WriteLine("3. Takip no / alıcı adına göre ara");
        Console.WriteLine("4. Ücretleri küçükten büyüğe sırala");
        Console.WriteLine("5. Hasılat özeti");
        Console.WriteLine("0. Çıkış");
        Console.Write("Seçiminiz: ");
    }

    private static void AddShipment()
    {
        if (shipmentCount >= Capacity)
        {
            Console.WriteLine($"Kayıt kapasitesi ({Capacity}) dolu. Yeni kayıt eklenemedi.");
            return;
        }

        Console.WriteLine("\n--- Yeni Gönderi ---");
        string sender = ReadRequiredText("Gönderici adı: ");
        string recipient = ReadRequiredText("Alıcı adı: ");
        decimal length = ReadPositiveDecimal("En (cm): ");
        decimal width = ReadPositiveDecimal("Boy (cm): ");
        decimal height = ReadPositiveDecimal("Yükseklik (cm): ");
        int transferRegions = ReadIntegerInRange("Aktarma bölgesi sayısı (0–100): ", 0, 100);

        decimal desi = CalculateDesi(length, width, height);
        (string packageClass, decimal baseFee) = DeterminePackage(desi);
        decimal transferFee = CalculateTransferFeeRecursive(transferRegions);
        decimal totalFee = baseFee + transferFee;
        string trackingCode = $"KRG-{shipmentCount + 1:0000}";

        var shipment = new Shipment(
            trackingCode, sender, recipient, length, width, height, desi,
            packageClass, transferRegions, baseFee, transferFee, totalFee);

        Shipments[shipmentCount] = shipment;
        Fees[shipmentCount] = totalFee;
        shipmentCount++;

        Console.WriteLine("\nGönderi kaydedildi.");
        PrintShipment(shipment);
    }

    private static decimal CalculateDesi(decimal length, decimal width, decimal height)
    {
        return (length * width * height) / 3000m;
    }

    private static (string PackageClass, decimal BaseFee) DeterminePackage(decimal desi)
    {
        if (desi < SmallDesiLimit)
        {
            return ("Küçük", SmallPackageRate);
        }

        if (desi < MediumDesiLimit)
        {
            return ("Orta", MediumPackageRate);
        }

        return ("Büyük", LargePackageRate);
    }

    // Her aktarma bölgesi için ek ücreti, taban durumuna ulaşana kadar toplar.
    private static decimal CalculateTransferFeeRecursive(int remainingRegions)
    {
        if (remainingRegions <= 0)
        {
            return 0m;
        }

        return TransferRate + CalculateTransferFeeRecursive(remainingRegions - 1);
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Bu alan boş bırakılamaz.");
        }
    }

    private static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value)
                && value > 0m && value <= 10000m)
            {
                return value;
            }

            Console.WriteLine("0'dan büyük ve 10.000 cm'den küçük/eşit bir sayı girin.");
        }
    }

    private static int ReadIntegerInRange(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"{minimum} ile {maximum} arasında bir tam sayı girin.");
        }
    }

    private static void ListShipments()
    {
        Console.WriteLine("\n--- Gönderi Listesi ---");
        if (shipmentCount == 0)
        {
            Console.WriteLine("Henüz kayıtlı gönderi yok.");
            return;
        }

        for (int i = 0; i < shipmentCount; i++)
        {
            PrintShipment(Shipments[i]!);
        }
    }

    private static void SearchShipments()
    {
        if (shipmentCount == 0)
        {
            Console.WriteLine("Arama yapmak için önce bir gönderi ekleyin.");
            return;
        }

        Console.WriteLine("1. Takip numarasıyla ara");
        Console.WriteLine("2. Alıcı adında ara");
        int searchType = ReadIntegerInRange("Arama türü (1–2): ", 1, 2);
        string query = ReadRequiredText("Aranacak metin: ");
        int matchCount = 0;

        for (int i = 0; i < shipmentCount; i++)
        {
            Shipment shipment = Shipments[i]!;
            bool isMatch = searchType == 1
                ? shipment.TrackingCode.Equals(query, StringComparison.OrdinalIgnoreCase)
                : shipment.Recipient.Contains(query, StringComparison.CurrentCultureIgnoreCase);

            if (isMatch)
            {
                PrintShipment(shipment);
                matchCount++;
            }
        }

        if (matchCount == 0)
        {
            Console.WriteLine("Eşleşen gönderi bulunamadı.");
        }
    }

    private static void SortAndListByFee()
    {
        if (shipmentCount == 0)
        {
            Console.WriteLine("Sıralanacak gönderi yok.");
            return;
        }

        // Aynı indeks aralığında ücret anahtarı ve gönderi kaydı birlikte sıralanır.
        Array.Sort(Fees, Shipments, 0, shipmentCount);
        Console.WriteLine("\n--- Ücrete Göre Artan Sıra ---");
        for (int i = 0; i < shipmentCount; i++)
        {
            PrintShipment(Shipments[i]!);
        }
    }

    private static void ShowRevenueSummary()
    {
        if (shipmentCount == 0)
        {
            Console.WriteLine("Özet için kayıtlı gönderi yok.");
            return;
        }

        decimal totalRevenue = 0m;
        int smallCount = 0;
        int mediumCount = 0;
        int largeCount = 0;

        foreach (Shipment? shipment in Shipments)
        {
            if (shipment is null) continue;
            totalRevenue += shipment.TotalFee;
            switch (shipment.PackageClass)
            {
                case "Küçük": smallCount++; break;
                case "Orta": mediumCount++; break;
                case "Büyük": largeCount++; break;
            }
        }

        Console.WriteLine($"Toplam gönderi: {shipmentCount}");
        Console.WriteLine($"Küçük / orta / büyük: {smallCount} / {mediumCount} / {largeCount}");
        Console.WriteLine($"Toplam tahmini hasılat: {totalRevenue.ToString("C2", CultureInfo.CurrentCulture)}");
    }

    private static void PrintShipment(Shipment shipment)
    {
        Console.WriteLine($"\nTakip no: {shipment.TrackingCode}");
        Console.WriteLine($"Gönderici / alıcı: {shipment.Sender} / {shipment.Recipient}");
        Console.WriteLine($"Ölçüler (cm): {shipment.LengthCm} × {shipment.WidthCm} × {shipment.HeightCm}");
        Console.WriteLine($"Desi / sınıf: {shipment.Desi:F2} / {shipment.PackageClass}");
        Console.WriteLine($"Taban ücret: {shipment.BaseFee.ToString("C2", CultureInfo.CurrentCulture)}");
        Console.WriteLine($"Aktarma ek ücreti ({shipment.TransferRegions} bölge): {shipment.TransferFee.ToString("C2", CultureInfo.CurrentCulture)}");
        Console.WriteLine($"Toplam: {shipment.TotalFee.ToString("C2", CultureInfo.CurrentCulture)}");
    }

    private sealed record Shipment(
        string TrackingCode,
        string Sender,
        string Recipient,
        decimal LengthCm,
        decimal WidthCm,
        decimal HeightCm,
        decimal Desi,
        string PackageClass,
        int TransferRegions,
        decimal BaseFee,
        decimal TransferFee,
        decimal TotalFee);
}
