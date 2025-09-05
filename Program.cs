//var bangunDatar1 = new BangunDatar("Segitiga");

using System.Runtime.InteropServices.Marshalling;

var lingkaran = new Lingkaran("Lingkaran 1", 14);
BangunDatar bangun = new BangunDatar("Bangun");
Segitiga segitiga = new Segitiga("Segitiga", 10, 15, 6);
Persegi persegi = new Persegi("Persegi", 4);
persegi.Info();
persegi.cetakLuas();
//bangun.Info();
//segitiga.Info();
//segitiga.cetakLuas();
lingkaran.Info();

class BangunDatar
{
    public string Nama;

    public BangunDatar(string nama)
    {
        Nama = nama;
    }

    public virtual double hitungLuas()
    {
        return 0;
    }

    public virtual double hitungKeliling()
    {
        return 0;
    }

    public virtual void Info()
    {
        Console.WriteLine($"Luas {this.Nama} dengan adalah {hitungLuas()}");
    }

    public virtual void cetakLuas()
    {
        Console.WriteLine($"Luas {this.Nama} adalah {this.hitungLuas()}");
    }

}

class Lingkaran : BangunDatar
{
    // pi * jari2 * jari2
    public string Nama;
    public double PI = 3.14;
    public int JariJari;

    public Lingkaran(string nama, int jarijari) : base(nama)
    {
        this.Nama = nama;
        JariJari = jarijari;
    }
    public override double hitungLuas()
    {
        Console.WriteLine("Ini menggunakan method pertama");
        return this.PI * JariJari * JariJari;
    }
    public override double hitungKeliling()
    {
        return this.PI * (this.JariJari + this.JariJari);
    }
    public string hitungLuasString()
    {
        Console.WriteLine("Ini menggunakan method string");
        return "Luas:" + (this.PI * JariJari * JariJari).ToString();
    }
    public double hitungLuas(double PI)
    {
        Console.WriteLine("Ini menggunakan method kedua");
        return PI * JariJari * JariJari;
    }
    public double hitungLuas(string PI)
    {
        Console.WriteLine("Ini menggunakan method ketiga");
        return double.Parse(PI) * JariJari * JariJari;
    }
    public void Info()
    {
        Console.WriteLine($"Luas {this.Nama}  adalah {this.hitungLuas()}");
    }
}

class Segitiga : BangunDatar
{
    public int tinggi;
    public int alas;
    public int sisi;
    public Segitiga(string nama, int tinggi, int alas, int sisi) : base(nama)
    {
        this.tinggi = tinggi;
        this.alas = alas;
        this.sisi = sisi;
        
    }

    public int hitungLuas()
    {
        return tinggi * alas / 2;
    }

    public override double hitungKeliling()
    {
        return sisi + sisi + alas;
    }

    public override void Info()
    {
        Console.WriteLine($"Bangun {this.Nama} Memiliki : ");
        Console.WriteLine($"Tingg : {this.tinggi}");
        Console.WriteLine($"Alas : {this.alas}");
        Console.WriteLine($"Sisi : {this.sisi}");
    }
    public override void cetakLuas()
    {
        Console.WriteLine($"Luas {this.Nama} adalah {this.hitungLuas()}");
    }
}

class Persegi : BangunDatar
{
    public int sisi;

    public Persegi(string nama, int sisi) : base(nama)
    {
        this.sisi = sisi ;
    }
    public override double hitungLuas()
    {
        return sisi * sisi;
    }
    public override double hitungKeliling()
    {
        return sisi * 4;
    }
    public override void Info()
    {
        Console.WriteLine($"Bangun {this.Nama} Memiliki : ");
        Console.WriteLine($"Sisi : {this.sisi}");
    }
}