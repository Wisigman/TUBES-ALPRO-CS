/*
 * APLIKASI MANAJEMEN KOPERASI
 *
 * Kelas       : 02
 * Kelompok    : 04
 *
 * Anggota:
 * 1. [Aqila Gemaliel Ramadhan - 110012630019]
 * 2. [Fariz Hadikusuma - 110012600184]
 * 3. [Medina Alyya Habibah -  110012600163]
 * 4. [WIsanggeni Gagah Ramadhan -  110012600128]
 *
 */

using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ManajemenKoperasi
{
    public class Barang
    {
        [JsonPropertyName("id")]
        public int ID_0204 { get; set; }
        [JsonPropertyName("nama")]
        public string Nama_0204 { get; set; } = "";
        [JsonPropertyName("kategori")]
        public string Kategori_0204 { get; set; } = "";
        [JsonPropertyName("harga")]
        public decimal Harga_0204 { get; set; }
        [JsonPropertyName("stok")]
        public int Stok_0204 { get; set; }
    }

    public class Transaksi
    {
        [JsonPropertyName("id")]
        public int ID_0204 { get; set; }
        [JsonPropertyName("barang_id")]
        public int BarangID_0204 { get; set; }
        [JsonPropertyName("nama_barang")]
        public string NamaBarang_0204 { get; set; } = "";
        [JsonPropertyName("jenis")]
        public string Jenis_0204 { get; set; } = "";
        [JsonPropertyName("jumlah")]
        public int Jumlah_0204 { get; set; }
        [JsonPropertyName("tanggal")]
        public DateTime Tanggal_0204 { get; set; }
    }

    public class Program
    {
        static Barang[] daftarBarang_0204 = Array.Empty<Barang>();
        static Transaksi[] daftarTransaksi_0204 = Array.Empty<Transaksi>();
        static string folderData_0204 = Path.Combine(Directory.GetCurrentDirectory(), "data");
        static string fileBarang_0204 = Path.Combine(folderData_0204, "barang.json");
        static string fileTransaksi_0204 = Path.Combine(folderData_0204, "transaksi.json");
        static CultureInfo wilayah_0204 = CultureInfo.GetCultureInfo("id-ID");
        static JsonSerializerOptions opsiJSON_0204 = new JsonSerializerOptions { WriteIndented = true };

        static void Main()
        {
            try
            {
                MuatData();
                MenuUtama();
            }
            catch (Exception ex_0204)
            {
                Console.WriteLine("Terjadi kesalahan: " + ex_0204.Message);
                Tunggu();
            }
        }

        static void MenuUtama()
        {
            bool menu_0204 = true;

            while (menu_0204)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        MANAJEMEN KOPERASI");
                Console.WriteLine("========================================");
                Console.WriteLine("[1] Dashboard");
                Console.WriteLine("[2] Tambah Barang");
                Console.WriteLine("[3] Tampilkan Barang");
                Console.WriteLine("[4] Ubah Barang");
                Console.WriteLine("[5] Hapus Barang");
                Console.WriteLine("[6] Cari Barang");
                Console.WriteLine("[7] Filter Barang");
                Console.WriteLine("[8] Stok Masuk");
                Console.WriteLine("[9] Stok Keluar");
                Console.WriteLine("[10] Riwayat Transaksi");
                Console.WriteLine("[0] Keluar");
                Console.WriteLine("========================================");

                int pilih_0204 = BacaInt("Pilih menu: ", 0, 10);

                try
                {
                    switch (pilih_0204)
                    {
                        case 1:
                            Dashboard();
                            break;
                        case 2:
                            TambahBarang();
                            break;
                        case 3:
                            TampilBarang(daftarBarang_0204);
                            Tunggu();
                            break;
                        case 4:
                            UbahBarang();
                            break;
                        case 5:
                            HapusBarang();
                            break;
                        case 6:
                            CariBarang();
                            break;
                        case 7:
                            FilterBarang();
                            break;
                        case 8:
                            UbahStok("MASUK");
                            break;
                        case 9:
                            UbahStok("KELUAR");
                            break;
                        case 10:
                            Riwayat();
                            break;
                        case 0:
                            menu_0204 = false;
                            Console.WriteLine("Program selesai.");
                            break;
                    }
                }
                catch (Exception ex_0204)
                {
                    Console.WriteLine("\n[ERROR] " + ex_0204.Message);
                    Console.WriteLine("Silakan ulangi proses.");
                    Tunggu();
                }
            }
        }

        static void MuatData()
        {
            Directory.CreateDirectory(folderData_0204);

            daftarBarang_0204 = BacaJSON<Barang>(fileBarang_0204);
            daftarTransaksi_0204 = BacaJSON<Transaksi>(fileTransaksi_0204);

            if (!File.Exists(fileBarang_0204) || !File.Exists(fileTransaksi_0204))
            {
                SimpanData();
            }
        }

        static T[] BacaJSON<T>(string lokasi_0204) where T : class
        {
            if (!File.Exists(lokasi_0204))
                return Array.Empty<T>();
            try
            {
                string isi_0204 = File.ReadAllText(lokasi_0204);

                if (string.IsNullOrWhiteSpace(isi_0204))
                    return Array.Empty<T>();

                return JsonSerializer.Deserialize<T[]>(isi_0204, opsiJSON_0204) ?? Array.Empty<T>();
            }
            catch (JsonException ex_0204)
            {
                string cadangan_0204 = lokasi_0204 + ".backup";
                File.Copy(lokasi_0204, cadangan_0204, true);

                Console.WriteLine("JSON tidak valid.");
                Console.WriteLine("File cadangan: " + cadangan_0204);
                Console.WriteLine(ex_0204.Message);
                return Array.Empty<T>();
            }
        }

        static void SimpanData()
        {
            Directory.CreateDirectory(folderData_0204);

            string jsonBarang_0204 = JsonSerializer.Serialize(daftarBarang_0204, opsiJSON_0204);
            string jsonTransaksi_0204 = JsonSerializer.Serialize(daftarTransaksi_0204, opsiJSON_0204);

            File.WriteAllText(fileBarang_0204, jsonBarang_0204);
            File.WriteAllText(fileTransaksi_0204, jsonTransaksi_0204);
        }

        static string BacaTeks(string pesan_0204)
        {
            while (true)
            {
                Console.Write(pesan_0204);
                string? input_0204 = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input_0204))
                    return input_0204.Trim();

                Console.WriteLine("Input tidak boleh kosong.");
            }
        }

        static int BacaInt(string pesan_0204, int min_0204, int max_0204)
        {
            while (true)
            {
                Console.Write(pesan_0204);
                string? input_0204 = Console.ReadLine();

                if (!int.TryParse(input_0204, out int nilai_0204))
                {
                    Console.WriteLine("Masukkan angka bulat.");
                    continue;
                }

                if (nilai_0204 < min_0204 || nilai_0204 > max_0204)
                {
                    Console.WriteLine($"Angka harus antara {min_0204} sampai {max_0204}");
                    continue;
                }

                return nilai_0204;
            }
        }

        static decimal BacaHarga(string pesan_0204)
        {
            while (true)
            {
                Console.Write(pesan_0204);
                string? input_0204 = Console.ReadLine();

                if (decimal.TryParse(input_0204, NumberStyles.Number, wilayah_0204, out decimal nilai_0204) && nilai_0204 > 0)
                {
                    return nilai_0204;
                }

                Console.WriteLine("Harga harus lebih dari 0.");
            }
        }

        static string Kategori()
        {
            Console.WriteLine("[1] Makanan/Minuman");
            Console.WriteLine("[2] Kerajinan");
            Console.WriteLine("[3] Lainnya");

            int pilih_0204 = BacaInt("Kategori: ", 1, 3);

            if (pilih_0204 == 1)
                return "makanan/minuman";
            if (pilih_0204 == 2)
                return "kerajinan";

            return "lainnya";
        }

        static string MataUang(decimal nilai_0204)
        {
            return $"{nilai_0204.ToString("C2", wilayah_0204)}";
        }

        static void Tunggu()
        {
            Console.WriteLine("\nTekan ENTER untuk kembali...");
            Console.ReadLine();
        }

        static int IndexBarang(int id_0204)
        {
            for (int i_0204 = 0; i_0204 < daftarBarang_0204.Length; i_0204++)
            {
                if (daftarBarang_0204[i_0204].ID_0204 == id_0204)
                    return i_0204;
            }

            return -1;
        }

        static int IDBarang()
        {
            int terbesar_0204 = 0;

            for (int i_0204 = 0; i_0204 < daftarBarang_0204.Length; i_0204++)
            {
                if (daftarBarang_0204[i_0204].ID_0204 > terbesar_0204)
                    terbesar_0204 = daftarBarang_0204[i_0204].ID_0204;
            }

            return terbesar_0204 + 1;
        }

        static int IDTransaksi()
        {
            int terbesar_0204 = 0;

            for (int i_0204 = 0; i_0204 < daftarTransaksi_0204.Length; i_0204++)
            {
                if (daftarTransaksi_0204[i_0204].ID_0204 > terbesar_0204)
                    terbesar_0204 = daftarTransaksi_0204[i_0204].ID_0204;
            }

            return terbesar_0204 + 1;
        }

        static void Dashboard()
        {
            Console.Clear();
            Console.WriteLine("============= DASHBOARD =============");

            int totalStok_0204 = 0;
            int barangHabis_0204 = 0;
            decimal nilaiStok_0204 = 0;

            for (int i_0204 = 0; i_0204 < daftarBarang_0204.Length; i_0204++)
            {
                Barang item_0204 = daftarBarang_0204[i_0204];

                totalStok_0204 += item_0204.Stok_0204;
                nilaiStok_0204 += item_0204.Harga_0204 * item_0204.Stok_0204;

                if (item_0204.Stok_0204 == 0)
                    barangHabis_0204++;
            }

            Console.WriteLine($"Jenis barang : {daftarBarang_0204.Length}");
            Console.WriteLine($"Total stok   : {totalStok_0204}");
            Console.WriteLine($"Stok habis   : {barangHabis_0204}");
            Console.WriteLine($"Nilai stok   : {MataUang(nilaiStok_0204)}");
            
            Tunggu();
        }

        static void TambahBarang()
        {
            Console.Clear();
            Console.WriteLine("============= TAMBAH BARANG =============");

            Barang baru_0204 = new Barang
            {
                ID_0204 = IDBarang(),
                Nama_0204 = BacaTeks("Nama barang: "),
                Kategori_0204 = Kategori(),
                Harga_0204 = BacaHarga("Harga: Rp"),
                Stok_0204 = BacaInt("Stok awal: ", 0, int.MaxValue)
            };

            Array.Resize(ref daftarBarang_0204, daftarBarang_0204.Length + 1);
            daftarBarang_0204[daftarBarang_0204.Length - 1] = baru_0204;
            SimpanData();

            Console.WriteLine("Barang berhasil ditambahkan.");
            Console.WriteLine("ID barang: " + baru_0204.ID_0204);
            Tunggu();
        }

        static void TampilBarang(Barang[] data_0204)
        {
            Console.Clear();
            Console.WriteLine("============= DAFTAR BARANG =============");

            if (data_0204.Length == 0)
            {
                Console.WriteLine("Data barang tidak ditemukan.");
                return;
            }

            Console.WriteLine("{0,-5} {1,-20} {2,-17} {3,15} {4,8}", "ID", "NAMA", "KATEGORI", "HARGA", "STOK");
            Console.WriteLine(new string('-', 72));

            for (int i_0204 = 0; i_0204 < data_0204.Length; i_0204++)
            {
                Barang item_0204 = data_0204[i_0204];

                Console.WriteLine("{0,-5} {1,-20} {2,-17} {3,15} {4,8}",
                    item_0204.ID_0204,
                    item_0204.Nama_0204,
                    item_0204.Kategori_0204,
                    MataUang(item_0204.Harga_0204),
                    item_0204.Stok_0204);
            }
        }

        static void UbahBarang()
        {
            Console.Clear();
            Console.WriteLine("============= UBAH BARANG =============");

            int id_0204 = BacaInt("ID barang: ", 1, int.MaxValue);
            int index_0204 = IndexBarang(id_0204);

            if (index_0204 == -1)
                throw new InvalidOperationException("Barang tidak ditemukan.");

            Barang item_0204 = daftarBarang_0204[index_0204];

            Console.WriteLine("Nama lama : " + item_0204.Nama_0204);
            Console.WriteLine("Harga lama: " + MataUang(item_0204.Harga_0204));
            Console.WriteLine("Stok lama : " + item_0204.Stok_0204);

            item_0204.Nama_0204 = BacaTeks("Nama baru: ");
            item_0204.Kategori_0204 = Kategori();
            item_0204.Harga_0204 = BacaHarga("Harga baru: Rp");
            item_0204.Stok_0204 = BacaInt("Stok baru: ", 0, int.MaxValue);
            SimpanData();

            Console.WriteLine("Barang berhasil diperbarui.");
            Tunggu();
        }

        static void HapusBarang()
        {
            Console.Clear();
            Console.WriteLine("============= HAPUS BARANG =============");

            int id_0204 = BacaInt("ID barang: ", 1, int.MaxValue);
            int index_0204 = IndexBarang(id_0204);

            if (index_0204 == -1)
                throw new InvalidOperationException("Barang tidak ditemukan.");

            Console.WriteLine("Barang: " + daftarBarang_0204[index_0204].Nama_0204);
            string konfirmasi_0204 = BacaTeks("Yakin hapus? (Y/N): ");

            if (konfirmasi_0204.ToUpper() != "Y")
            {
                Console.WriteLine("Penghapusan dibatalkan.");
                Tunggu();
                return;
            }

            Barang[] baru_0204 = new Barang[daftarBarang_0204.Length - 1];

            int posisi_0204 = 0;

            for (int i_0204 = 0; i_0204 < daftarBarang_0204.Length; i_0204++)
            {
                if (i_0204 != index_0204)
                {
                    baru_0204[posisi_0204] = daftarBarang_0204[i_0204];
                    posisi_0204++;
                }
            }

            daftarBarang_0204 = baru_0204;
            SimpanData();

            Console.WriteLine("Barang berhasil dihapus.");
            Tunggu();
        }

        static void CariBarang()
        {
            Console.Clear();
            Console.WriteLine("============= CARI BARANG =============");

            string kata_0204 = BacaTeks("Nama barang: ").ToLowerInvariant();

            Barang[] hasil_0204 = Array.Empty<Barang>();

            for (int i_0204 = 0; i_0204 < daftarBarang_0204.Length; i_0204++)
            {
                string nama_0204 =
                    daftarBarang_0204[i_0204].Nama_0204.ToLowerInvariant();

                if (nama_0204.Contains(kata_0204))
                {
                    Array.Resize(ref hasil_0204, hasil_0204.Length + 1);
                    hasil_0204[hasil_0204.Length - 1] = daftarBarang_0204[i_0204];
                }
            }

            TampilBarang(hasil_0204);
            Tunggu();
        }

        static void FilterBarang()
        {
            Console.Clear();
            Console.WriteLine("============= FILTER BARANG =============");
            Console.WriteLine("[1] Makanan/Minuman");
            Console.WriteLine("[2] Kerajinan");
            Console.WriteLine("[3] Lainnya");
            Console.WriteLine("[4] Stok Tersedia");
            Console.WriteLine("[5] Stok Habis");

            int pilih_0204 = BacaInt("Pilih filter: ", 1, 5);

            Barang[] hasil_0204 = Array.Empty<Barang>();

            for (int i_0204 = 0; i_0204 < daftarBarang_0204.Length; i_0204++)
            {
                Barang item_0204 = daftarBarang_0204[i_0204];
                bool sesuai_0204 = false;

                if (pilih_0204 == 1 && item_0204.Kategori_0204 == "makanan/minuman")
                    sesuai_0204 = true;
                else if (pilih_0204 == 2 && item_0204.Kategori_0204 == "kerajinan")
                    sesuai_0204 = true;
                else if (pilih_0204 == 3 && item_0204.Kategori_0204 == "lainnya")
                    sesuai_0204 = true;
                else if (pilih_0204 == 4 && item_0204.Stok_0204 > 0)
                    sesuai_0204 = true;
                else if (pilih_0204 == 5 && item_0204.Stok_0204 == 0)
                    sesuai_0204 = true;
                    
                if (sesuai_0204)
                {
                    Array.Resize(ref hasil_0204, hasil_0204.Length + 1);
                    hasil_0204[hasil_0204.Length - 1] = item_0204;
                }
            }

            TampilBarang(hasil_0204);
            Tunggu();
        }

        static void UbahStok(string jenis_0204)
        {
            Console.Clear();
            Console.WriteLine("============= STOK " + jenis_0204 + " =============");

            int id_0204 = BacaInt("ID barang: ", 1, int.MaxValue);
            int index_0204 = IndexBarang(id_0204);

            if (index_0204 == -1)
                throw new InvalidOperationException("Barang tidak ditemukan.");

            Barang item_0204 = daftarBarang_0204[index_0204];

            Console.WriteLine("Nama barang: " + item_0204.Nama_0204);
            Console.WriteLine("Stok saat ini: " + item_0204.Stok_0204);

            int jumlah_0204 = BacaInt("Jumlah stok: ", 1, int.MaxValue);

            if (jenis_0204 == "KELUAR" && jumlah_0204 > item_0204.Stok_0204)
                throw new InvalidOperationException("Stok tidak mencukupi.");

            if (jenis_0204 == "MASUK")
            {
                item_0204.Stok_0204 = checked(item_0204.Stok_0204 + jumlah_0204);
            }
            else
            {
                item_0204.Stok_0204 -= jumlah_0204;
            }

            Transaksi transaksiBaru_0204 = new Transaksi
            {
                ID_0204 = IDTransaksi(),
                BarangID_0204 = item_0204.ID_0204,
                NamaBarang_0204 = item_0204.Nama_0204,
                Jenis_0204 = jenis_0204,
                Jumlah_0204 = jumlah_0204,
                Tanggal_0204 = DateTime.Now
            };

            Array.Resize(ref daftarTransaksi_0204, daftarTransaksi_0204.Length + 1);
            daftarTransaksi_0204[daftarTransaksi_0204.Length - 1] = transaksiBaru_0204;
            SimpanData();

            Console.WriteLine("Stok berhasil diperbarui.");
            Console.WriteLine("Stok sekarang: " + item_0204.Stok_0204);
            Tunggu();
        }

        static void Riwayat()
        {
            Console.Clear();
            Console.WriteLine("============= RIWAYAT TRANSAKSI =============");

            if (daftarTransaksi_0204.Length == 0)
            {
                Console.WriteLine("Belum ada transaksi.");
                Tunggu();
                return;
            }

            Console.WriteLine("{0,-5} {1,-20} {2,-10} {3,8} {4,-20}", "ID", "NAMA BARANG", "JENIS", "JUMLAH", "TANGGAL");
            Console.WriteLine(new string('-', 70));

            for (int i_0204 = daftarTransaksi_0204.Length - 1; i_0204 >= 0; i_0204--)
            {
                Transaksi item_0204 = daftarTransaksi_0204[i_0204];
                Console.WriteLine("{0,-5} {1,-20} {2,-10} {3,8} {4,-20}", 
                    item_0204.ID_0204, 
                    item_0204.NamaBarang_0204, 
                    item_0204.Jenis_0204, 
                    item_0204.Jumlah_0204, 
                    item_0204.Tanggal_0204.ToString("dd-MM-yyyy HH:mm"));
            }

            Tunggu();
        }
    }
}