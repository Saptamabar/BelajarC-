// aggregation (dari luar)
var buku_uud = new Buku("UUD 1945", "Jokowi");
var buku_laskar_pelangi = new Buku("Laskar Pelangi", "Andrea Hirata");
var rak_buku_1 = new RakBuku(20, 30);
rak_buku_1.list_buku.Add(buku_uud);
rak_buku_1.list_buku.Add(buku_laskar_pelangi);

// composition (dari dalam)
//var mesin_dunlop = new MesinMobil("dunlop", true);
//var mobil = new Mobil("merah", 180, "Hyundai Corolla");

//Jadwal jadwalKelasA = new Jadwal("jadwalKelasA");
//siswa siswa1 = new siswa { Nama = "Erik" };
//siswa siswa2 = new siswa { Nama = "Raka" };
//mataPelajaran mataPelajaran1 = new mataPelajaran { NamaMapel = "Matematika", Waktu = "Selasa, 07.00" };
//mataPelajaran mataPelajaran2 = new mataPelajaran { NamaMapel = "IPA", Waktu = "Rabu, 09.00" };
//jadwalKelasA.TambahmataPelajaran(mataPelajaran1);
//jadwalKelasA.TambahmataPelajaran(mataPelajaran2);
//jadwalKelasA.Tambahsiswa(siswa1);
//jadwalKelasA.Tambahsiswa(siswa2);

//jadwalKelasA.tampilkaninfo();

CPU CPU = new CPU("Intel");
Komputer komputer = new Komputer("ROG",CPU);
komputer.TampilkanInfo();


// aggregation (dari luar)
class Buku
{
    string judul;
    string penulis;

    public Buku(string judul, string penulis)
    {
        this.judul = judul;
        this.penulis = penulis;
    }
}

class RakBuku
{
    public List<Buku> list_buku = new();
    int panjang;
    int lebar;

    public RakBuku(int panjang, int lebar)
    {
        this.panjang = panjang;
        this.lebar = lebar;
    }
}

// composition (dari dalam)
class Mobil
{
    //Supir;
    //List<Penumpang>;
    MesinMobil mesin = new MesinMobil("Dunlop", true);
    string warna;
    int kecepatan_max;
    string merk;

    public Mobil(string warna, int kecepatan_max, string merk)
    {
        this.warna = warna;
        this.kecepatan_max = kecepatan_max;
        this.merk = merk;
    }

    public void mengemudi()
    {
        Console.WriteLine($"mobil dikemudikan dengan mesin {this.mesin}");
    }
}

class MesinMobil
{
    string merk;
    bool kondisi;

    public MesinMobil(string merk, bool kondisi) { this.merk = merk; }
}

class siswa
{
    public string Nama;
}

class mataPelajaran
{
    public string NamaMapel;
    public string Waktu;
}

class Jadwal
{
    public string Nama;
    public List<siswa> siswas = new List<siswa>();
    public List<mataPelajaran> mataPelajarans = new List<mataPelajaran>();
    public Jadwal(string nama)
    {
        this.Nama = nama;
    }

    public void Tambahsiswa(siswa siswa)
    {
        this.siswas.Add(siswa);
    }
    public void TambahmataPelajaran(mataPelajaran mataPelajaran)
    {
        this.mataPelajarans.Add(mataPelajaran);
    }
    public void tampilkaninfo()
    {
        Console.WriteLine($"--jadwal {this.Nama}--");
        Console.WriteLine("Daftar Siswa : ");
        foreach (siswa siswa in siswas) {
            Console.WriteLine($"Nama : {siswa.Nama}");
        }
        Console.WriteLine("Daftar MataPelajaran : ");
        foreach (mataPelajaran mataPelajaran in this.mataPelajarans)
        {
            Console.WriteLine($"Nama : {mataPelajaran.NamaMapel}");
            Console.WriteLine($"Jam : {mataPelajaran.Waktu}");
        }

    }
}

class CPU
{
    public string Model;
    public CPU(string model)
    {
        this.Model = model;
    }
}

class Komputer
{
    public string Nama;
    public CPU CPU;
    public Komputer(string Nama, CPU cpu)
    {
        this .Nama = Nama;
        this.CPU = cpu;
    }
    public void TampilkanInfo()
    {
        Console.WriteLine($"Komputer {this.Nama} CPU {this.CPU.Model}");
    }
}