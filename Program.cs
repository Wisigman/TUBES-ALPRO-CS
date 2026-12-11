/* APLIKASI MANAJEMEN KOPERASI
 * Kelompok 4
 * Anggota      :
 * 1. [NAMA - NIM]
 * 2. [NAMA - NIM]
 * 3. [NAMA - NIM]
 * 4. WISANGGENI GAGAH RAMADHAN
 */

using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ManajemenKoperasi{
    public class Barang
    {
        [JsonPropertyName("id")]
        public int ID { get; set; }

        [JsonPropertyName("nama")]
        public string Nama { get; set; } = "";

        [JsonPropertyName("kategori")]
        public string Kategori { get; set; } = "";

        [JsonPropertyName("harga")]
        public decimal Harga { get; set; }

        [JsonPropertyName("stok")]
        public int Stok { get; set; }
    }

    public class Transaksi
    {
        [JsonPropertyName("id")]
        public int ID { get; set; }

        [JsonPropertyName("barang_id")]
        public int barangID { get; set; }

        [JsonPropertyName("nama_barang")]
        public string namaBarang { get; set; } = "";

        [JsonPropertyName("jenis")]
        public string Jenis { get; set; } = "";

        [JsonPropertyName("jumlah")]
        public int Jumlah { get; set; }

        [JsonPropertyName("tanggal")]
        public DateTime Tanggal { get; set; }
    }

    public class Program
    {
        private static Barang[] barang = Array.Empty<Barang>();
        private static Transaksi[] transaksi = Array.Empty<Transaksi>();
        private static readonly string data = Path.Combine(Directory.GetCurrentDirectory(), "data");
        private static readonly string Barang = Path.Combine(data, "barang.json");
        private static readonly string Transaksi = Path.Combine(data, "transaksi.json");
        private static readonly CultureInfo wilayah = CultureInfo.GetCultureInfo("id-ID");
        private static readonly JsonSerializerOptions JSON = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static void Main()
        {
            try
            {
                MuatData();
                MenuUtama();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Terjadi kesalahan aplikasi: " + ex.Message);
                Console.WriteLine("Periksa folder data dan file JSON, lalu jalankan kembali program.");
            }
        }

        // -------------------- MENU UTAMA --------------------

        private static void MenuUtama()
        {
            bool menu = true;

            while (menu)
            {
                Console.Clear();
                Console.WriteLine("====================================================");
                Console.WriteLine("          MANAJEMEN KOPERASI");
                Console.WriteLine("====================================================");
                Console.WriteLine("[1] Dashboard");
                Console.WriteLine("[2] Tambah Barang");
                Console.WriteLine("[3] Tampilkan Semua Barang");
                Console.WriteLine("[4] Ubah Barang");
                Console.WriteLine("[5] Hapus Barang");
                Console.WriteLine("[6] Cari Barang");
                Console.WriteLine("[7] Filter Barang");
                Console.WriteLine("[8] Stok Masuk");
                Console.WriteLine("[9] Stok Keluar");
                Console.WriteLine("[10] Riwayat Transaksi Stok");
                Console.WriteLine("[0] Keluar");
                Console.WriteLine("----------------------------------------------------");

                int pilihan = BacaInt("Pilih menu: ", 0, 10);

                try
                {
                    switch (pilihan)
                    {
                        case 1: Dashboard(); break;
                        case 2: TambahBarang(); break;
                        case 3: TampilBarang(barang); break;
                        case 4: UbahBarang(); break;
                        case 5: HapusBarang(); break;
                        case 6: CariBarang(); break;
                        case 7: FilterBarang(); break;
                        case 8: UbahStok("MASUK"); break;
                        case 9: UbahStok("KELUAR"); break;
                        case 10: TampilRiwayat(transaksi); break;
                        case 0: menu = false;
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\n[ERROR] " + ex.Message);
                    Menu();
                }
            }
        }

        // -------------------- JSON: BACA DAN SIMPAN --------------------

        private static void MuatData()
        {
            Directory.CreateDirectory(data);
            barang = BacaJson<Barang>(Barang);
            transaksi = BacaJson<Transaksi>(Transaksi);

            // Buat JSON kosong untuk program yang baru pertama kali dijalankan.
            if (!File.Exists(Barang) || !File.Exists(Transaksi))
                SimpanData();
        }

        private static T[] BacaJson<T>(string path) where T : class
        {
            if (!File.Exists(path))
                return Array.Empty<T>();

            try
            {
                string isi = File.ReadAllText(path);
                return JsonSerializer.Deserialize<T[]>(isi, JSON) ?? Array.Empty<T>();
            }
            catch (JsonException ex)
            {
                // File rusak tidak langsung ditimpa; salin sebagai file cadangan.
                string cadangan = path + ".rusak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                File.Copy(path, cadangan, true);
                Console.WriteLine("Peringatan: JSON tidak valid. Salinan dibuat: " + Path.GetFileName(cadangan));
                Console.WriteLine("Detail: " + ex.Message);
                return Array.Empty<T>();
            }
        }

        private static void SimpanData()
        {
            Directory.CreateDirectory(data);
            string jsonBarang = JsonSerializer.Serialize(barang, JSON);
            string jsonTransaksi = JsonSerializer.Serialize(transaksi, JSON);
            File.WriteAllText(Barang, jsonBarang);
            File.WriteAllText(Transaksi, jsonTransaksi);
        }

        // -------------------- INPUT DAN UTILITAS --------------------

        private static string Baca(string pesan)
        {
            while (true)
            {
                Console.Write(pesan);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Input tidak boleh kosong. Silakan coba lagi.");
            }
        }

        private static int BacaInt(string pesan, int min, int max)
        {
            while (true)
            {
                Console.Write(pesan);
                string? input = Console.ReadLine();

                if (!int.TryParse(input, out int nilai))
                {
                    Console.WriteLine("Format salah. Masukkan bilangan bulat.");
                    continue;
                }

                if (nilai < min || nilai > max)
                {
                    Console.WriteLine($"Masukkan angka antara {min} dan {max}.");
                    continue;
                }

                return nilai;
            }
        }

        private static decimal Harga(string pesan)
        {
            while (true)
            {
                Console.Write(pesan);
                string? input = Console.ReadLine();

                if (decimal.TryParse(input, NumberStyles.Number, wilayah, out decimal nilai) && nilai > 0)
                    return nilai;

                Console.WriteLine("Harga harus berupa angka lebih dari 0. Contoh: 9000.");
            }
        }

        private static string Kategori()
        {
            Console.WriteLine("[1] Makanan");
            Console.WriteLine("[2] Minuman");
            Console.WriteLine("[3] Kerajinan");
            int pilih = BacaInt("Pilih Kategori: ", 1, 3);
            if (pilih == 1)
                    return "makanan";
                else if (pilih == 2)
                    return "minuman";
                else
            return "kerajinan";
        }

        private static int Index(int id)
        {
            for (int i = 0; i < barang.Length; i++)
            {
                if (barang[i].ID == id)
                    return i;
            }
            return -1;
        }

        private static int ID()
        {
            int terbesar = 0;
            for (int i = 0; i < barang.Length; i++)
                if (barang[i].ID > terbesar)
                    terbesar = barang[i].ID;
            return terbesar + 1;
        }

        private static void Menu()
        {
            Console.WriteLine("\nTekan ENTER untuk kembali ke menu...");
            Console.ReadLine();
        }

        private static string Harga(decimal nilai)
        {
            return "Rp" + nilai.ToString("N0", wilayah);
        }

        // -------------------- DASHBOARD --------------------

        private static void Dashboard()
        {
            Console.Clear();
            Console.WriteLine("============== DASHBOARD STOK ==============");
            int total = 0;
            int habis = 0;
            decimal nilai = 0;

            for (int i = 0; i < barang.Length; i++)
            {
                total += barang[i].Stok;
                nilai += barang[i].Stok * barang[i].Harga;
                if (barang[i].Stok == 0)
                    habis++;
            }

            Console.WriteLine("Jumlah jenis barang : " + barang.Length);
            Console.WriteLine("Total unit stok     : " + total);
            Console.WriteLine("Barang stok habis   : " + habis);
            Console.WriteLine("Nilai seluruh stok  : " + Harga(nilai));
            Menu();
        }

        // -------------------- CRUD BARANG --------------------

        private static void TambahBarang()
        {
            Console.Clear();
            Console.WriteLine("============== TAMBAH BARANG ==============");
            Barang data = new Barang
            {
                ID = ID(),
                Nama = Baca("Nama barang: "),
                Kategori = Kategori(),
                Harga = Harga("Harga barang (Rp): "),
                Stok = BacaInt("Stok awal: ", 0, int.MaxValue)
            };

            Array.Resize(ref barang, barang.Length + 1);
            barang[barang.Length - 1] = data;
            SimpanData();
            Console.WriteLine("Barang berhasil ditambahkan. ID barang: " + data.ID);
            Menu();
        }

        private static void TampilBarang(Barang[] dataBarang)
        {
            Console.Clear();
            Console.WriteLine("================ DAFTAR BARANG ================");
            if (dataBarang.Length == 0)
            {
                Console.WriteLine("Belum ada data barang.");
                Menu();
                return;
            }

            Console.WriteLine("{0,-5} {1,-22} {2,-14} {3,15} {4,8}", "ID", "NAMA", "KATEGORI", "HARGA", "STOK");
            Console.WriteLine(new string('-', 70));
            for (int i = 0; i < dataBarang.Length; i++)
            {
                Barang item = dataBarang[i];
                Console.WriteLine("{0,-5} {1,-22} {2,-14} {3,15} {4,8}",
                    item.ID,
                    Nama(item.Nama, 21),
                    item.Kategori,
                    Harga(item.Harga),
                    item.Stok);
            }
            Menu();
        }

        private static string Nama(string nama, int panjang)
        {
            return nama.Length <= panjang ? nama : nama.Substring(0, panjang - 3) + "...";
        }

        private static void UbahBarang()
        {
            Console.Clear();
            Console.WriteLine("============== UBAH BARANG ==============");
            int id = BacaInt("Masukkan ID barang: ", 1, int.MaxValue);
            int index = Index(id);
            if (index == -1)
                throw new InvalidOperationException("Barang dengan ID tersebut tidak ditemukan.");

            Barang data = barang[index];
            Console.WriteLine("Kosongkan perubahan dengan mengetik - untuk mempertahankan data lama.");

            Console.Write("Nama [" + data.Nama + "]: ");
            string? namaBaru = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(namaBaru) && namaBaru.Trim() != "-")
                data.Nama = namaBaru.Trim();

            Console.WriteLine($"Kategori sekarang: {data.Kategori} (1 makanan, 2 minuman, 3 kerajinan, 0 tetap)");
            int kategoriBaru = BacaInt("Kategori baru: ", 0, 3);
            if (kategoriBaru == 1) data.Kategori = "makanan";
            if (kategoriBaru == 2) data.Kategori = "minuman";
            if (kategoriBaru == 3) data.Kategori = "kerajinan";

            Console.WriteLine("Harga sekarang: " + Harga(data.Harga));
            Console.Write("Harga baru (0 untuk tetap): ");
            string? hargaInput = Console.ReadLine();
            if (decimal.TryParse(hargaInput, NumberStyles.Number, wilayah, out decimal hargaBaru) && hargaBaru > 0)
                data.Harga = hargaBaru;
            else if (hargaInput != "0" && !string.IsNullOrWhiteSpace(hargaInput))
                Console.WriteLine("Harga tidak valid, harga lama dipertahankan.");

            Console.WriteLine("Stok sekarang: " + data.Stok);
            Console.Write("Stok baru (kosongkan untuk tetap): ");
            string? stokInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(stokInput))
            {
                if (int.TryParse(stokInput, out int stokBaru) && stokBaru >= 0)
                    data.Stok = stokBaru;
                else
                    Console.WriteLine("Stok tidak valid, stok lama dipertahankan.");
            }

            SimpanData();
            Console.WriteLine("Data barang berhasil diperbarui.");
            Menu();
        }

        private static void HapusBarang()
        {
            Console.Clear();
            Console.WriteLine("============== HAPUS BARANG ==============");
            int id = BacaInt("Masukkan ID barang: ", 1, int.MaxValue);
            int index = Index(id);
            if (index == -1)
                throw new InvalidOperationException("Barang dengan ID tersebut tidak ditemukan.");

            Console.Write("Yakin ingin menghapus " + barang[index].Nama + "? (y/n): ");
            string? konfirmasi = Console.ReadLine();
            if (konfirmasi == null || konfirmasi.Trim().ToLower() != "y")
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                Menu();
                return;
            }

            Barang[] dataBaru = new Barang[barang.Length - 1];
            int tujuan = 0;
            for (int i = 0; i < barang.Length; i++)
            {
                if (i != index)
                    dataBaru[tujuan++] = barang[i];
            }

            barang = dataBaru;
            SimpanData();
            Console.WriteLine("Barang berhasil dihapus.");
            Menu();
        }

        // -------------------- SEARCHING DAN FILTERING --------------------

        private static void CariBarang()
        {
            Console.Clear();
            Console.WriteLine("============== CARI BARANG ==============");
            string kata = Baca("Masukkan nama barang: ");
            Barang[] hasil = barang.Where(item => item.Nama.Contains(kata, StringComparison.OrdinalIgnoreCase)).ToArray();
            TampilBarang(hasil);
        }

        private static void FilterBarang()
        {
            Console.Clear();
            Console.WriteLine("============== FILTER BARANG ==============");
            Console.WriteLine("[1] Kategori Makanan");
            Console.WriteLine("[2] Kategori Minuman");
            Console.WriteLine("[3] Kategori kerajinan");
            Console.WriteLine("[4] Stok tersedia");
            Console.WriteLine("[5] Stok habis");
            int pilihan = BacaInt("Pilih filter: ", 1, 5);
            Barang[] hasil;

            if (pilihan == 1)
                hasil = barang.Where(item => item.Kategori == "makanan").ToArray();
            else if (pilihan == 2)
                hasil = barang.Where(item => item.Kategori == "minuman").ToArray();
            else if (pilihan == 3)
                hasil = barang.Where(item => item.Kategori == "kerajinan").ToArray();
            else if (pilihan == 4)
                hasil = barang.Where(item => item.Stok > 0).ToArray();
            else
                hasil = barang.Where(item => item.Stok == 0).ToArray();

            TampilBarang(hasil);
        }

        // -------------------- STOK MASUK DAN KELUAR --------------------

        private static void UbahStok(string jenis)
        {
            Console.Clear();
            Console.WriteLine("============== STOK " + jenis + " ==============");
            int id = BacaInt("ID barang: ", 1, int.MaxValue);
            int index = Index(id);
            if (index == -1)
                throw new InvalidOperationException("Barang tidak ditemukan.");

            Barang data = barang[index];
            Console.WriteLine("Nama barang : " + data.Nama);
            Console.WriteLine("Stok saat ini: " + data.Stok);
            int jumlah = BacaInt("Jumlah " + jenis.ToLower() + ": ", 1, int.MaxValue);

            if (jenis == "KELUAR" && jumlah > data.Stok)
                throw new InvalidOperationException("Stok tidak mencukupi. Stok tersedia: " + data.Stok);

            if (jenis == "MASUK")
                data.Stok += jumlah;
            else
                data.Stok -= jumlah;

            Transaksi transaksiBaru = new Transaksi
            {
                ID = transaksi.Length == 0 ? 1 : transaksi.Max(item => item.ID) + 1,
                barangID = data.ID,
                namaBarang = data.Nama,
                Jenis = jenis,
                Jumlah = jumlah,
                Tanggal = DateTime.Now
            };

            Array.Resize(ref transaksi, transaksi.Length + 1);
            transaksi[transaksi.Length - 1] = transaksiBaru;
            SimpanData();

            Console.WriteLine("Stok berhasil diperbarui.");
            Console.WriteLine("Stok sekarang: " + data.Stok);
            Menu();
        }

        private static void TampilRiwayat(Transaksi[] dataTransaksi)
        {
            Console.Clear();
            Console.WriteLine("================ RIWAYAT STOK ================");
            if (dataTransaksi.Length == 0)
            {
                Console.WriteLine("Belum ada transaksi stok.");
                Menu();
                return;
            }

            Console.WriteLine("{0,-5} {1,-20} {2,-10} {3,8} {4,-18}", "ID", "BARANG", "JENIS", "JUMLAH", "TANGGAL");
            Console.WriteLine(new string('-', 68));
            for (int i = dataTransaksi.Length - 1; i >= 0; i--)
            {
                Transaksi item = dataTransaksi[i];
                Console.WriteLine("{0,-5} {1,-20} {2,-10} {3,8} {4,-18}",
                    item.ID,
                    Nama(item.namaBarang, 19),
                    item.Jenis,
                    item.Jumlah,
                    item.Tanggal.ToString("dd-MM-yyyy HH:mm"));
            }
            Menu();
        }
    }
}