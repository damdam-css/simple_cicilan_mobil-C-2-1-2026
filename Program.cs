using System.Globalization;
class mobil
{
    public static void Main(string[] args)
    {
        CultureInfo cultureId = CultureInfo.CreateSpecificCulture("id-ID");
        Console.WriteLine("=== SELAMAT DATANG DI ESEMKA CAR SHOP ===");
        Console.WriteLine("\n-- program cicilan mobi --");
        Console.WriteLine("daftar mobil dan harga:");
        Console.WriteLine("1. Toyota Avanza          - Rp 250.000.000");
        Console.WriteLine("2. Honda Brio             - Rp 210.000.000");
        Console.WriteLine("3. Mitshubishi Expander   - Rp 300.000.000");
        Console.WriteLine("4. Suzuki Ertiga          - Rp 230.000.000");
        Console.WriteLine("\nmasukkan pilihan mobil (1-4): ");
        string pilihan = Console.ReadLine();
        int sisapinjaman = 0;
        string mobil = "";
        int harga = 0;
        int DP = 0;
        int bunga = 0;
        double bungaPerbulan = 0;
        int lamaCicilan = 0;

        switch (pilihan)
        {
            case "1":
                mobil = "Toyota Avanza";
                harga = 250000000;
                break;
            case "2":
                mobil = "Honda Brio";
                harga = 210000000;
                break;
            case "3":
                mobil = "Mitshubishi Expander";
                harga = 300000000;
                break;
            case "4":
                mobil = "Suzuki Ertiga";
                harga = 230000000;
                break;
        }
        Console.WriteLine("\npilihan mobil anda adalah :" + mobil + "  dengan harga :  Rp." + harga);
        Console.WriteLine("\n-- proses cicilan --");
        Console.Write("masukkan uang DP : ");
        DP = int.Parse(Console.ReadLine());
        Console.Write("masukkan lama cicilan : ");
        lamaCicilan = int.Parse(Console.ReadLine());
        Console.Write("masukkan suku bunga tahunan : ");
        bunga = int.Parse(Console.ReadLine());

        sisapinjaman = harga - DP;
        bungaPerbulan = (sisapinjaman * bunga / 100) / 12;
        double cicilanPerbulan = (sisapinjaman / lamaCicilan) + bungaPerbulan;
        Console.WriteLine("\n-- rincian cicilan --");
        Console.WriteLine("pilihan mobil      : " + mobil);
        Console.WriteLine("harga mobil        : Rp." + harga.ToString("N0", cultureId));
        Console.WriteLine("sisa pinjaman      : Rp." + sisapinjaman.ToString("N0", cultureId));
        Console.WriteLine("bunga per bulan    : Rp." + bungaPerbulan.ToString("N0", cultureId));
        Console.WriteLine("cicilan per bulan  : Rp." + cicilanPerbulan.ToString("N0", cultureId));
    }
}