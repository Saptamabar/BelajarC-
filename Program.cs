var kuda = new Kuda("Kuda");
var burung = new Burung("Burung");
var ikan = new Ikan("Ikan");

var Mawar = new Mawar("Merah", "Mawar Kuburan", "Mawar");

Console.WriteLine("Kuda");
kuda.Bernafas();
kuda.Bergerak();
kuda.Makan();
kuda.Ekskresi();

Console.WriteLine("\nBERGERAK");
kuda.Bergerak();
burung.Bergerak();
ikan.Bergerak();

Console.WriteLine("\nBERSUARA");
kuda.Bersuara();
burung.Bersuara();
ikan.Bersuara();

Console.WriteLine("\nINFO");
kuda.GetInfo();
burung.GetInfo();
ikan.GetInfo();

Console.WriteLine("\nImplementasi Interface");
Mawar.BerkembangBiak();
Mawar.Bernafas();
Mawar.Ekskresi();
Mawar.Makan();

public interface IMahlukHidup
{
    void Makan();
    void BerkembangBiak();
    void Bernafas();
    void Ekskresi();
}

public abstract class Tumbuhan : IMahlukHidup
{
    public string Nama { get; set; }

    public void BerkembangBiak()
    {
        Console.WriteLine($"{this.Nama} sedang Berkembang");
    }

    public void Bernafas()
    {
        Console.WriteLine($"{this.Nama} sedang bernafas");
    }

    public void Ekskresi()
    {
        Console.WriteLine($"{this.Nama} Sedang Mengeluarkan Zat Sisa");
    }

    public void Makan()
    {
        Console.WriteLine($"{this.Nama} Sedang Berfotosintesis");
    }
}

public class Mawar : Tumbuhan
{
    public string warna { get; set; }
    public string jenis { get; set; }
    public Mawar(string warna, string jenis, string nama)
    {
        this.warna = warna;
        this.jenis = jenis;
        this.Nama = nama;
    }
}

public abstract class Hewan
{
    public string Nama { get; set; }

    public Hewan(string nama)
    {
        this.Nama = nama;
    }

    //method kontrak
    public abstract void Bergerak();
    public abstract void Bersuara();

    //method umum
    public void GetInfo()
    {
        Console.WriteLine($"Hewan ini bernama {Nama}");
    }
}

public class Kuda : Hewan,IMahlukHidup
{
    public Kuda(string nama) : base(nama) { }

    public override void Bergerak()
    {
        Console.WriteLine($"{Nama} berlari");
    }

    public void BerkembangBiak()
    {
        Console.WriteLine($"{Nama} berkembang biak dan memiliki anak");
    }

    public void Bernafas()
    {
        Console.WriteLine($"{Nama} sedang bernafas");
    }

    public override void Bersuara()
    {
        Console.WriteLine($"{Nama} bersuara Hiiiiih!");
    }

    public void Ekskresi()
    {
        Console.WriteLine($"{Nama} sedang berak");
    }

    public void Makan()
    {
        Console.WriteLine($"{Nama} sedang makan");
    }
}

public class Burung : Hewan
{
    public Burung(string nama) : base(nama) { }

    public override void Bergerak()
    {
        Console.WriteLine($"{Nama} terbang");
    }

    public override void Bersuara()
    {
        Console.WriteLine($"{Nama} bersuara Cuittt cuittt!");
    }
}

public class Ikan : Hewan
{
    public Ikan(string nama) : base(nama) { }

    public override void Bergerak()
    {
        Console.WriteLine($"{Nama} berenang");
    }

    public override void Bersuara()
    {
        Console.WriteLine($"{Nama} tidak bersuara");
    }
}