class Program
{
    public static void Main()
    {
        Rekening rekening = new Rekening("202","Raka",1000000000);
        rekening.Tampilkaninfo();
        rekening.Setor(200000);
        rekening.Tampilkaninfo();
        rekening.Tarik(1000000000);
        rekening.Tampilkaninfo();

    }
}

//Soal Nomer 2

class Rekening
{
    private string NomerRek { get; }
    private string NamaPemilik { get; set; } 
    private double Saldo { get; set; } 

    public Rekening(string norek,string pemilik, double saldo)
    {
        this.NomerRek = norek;
        this.NamaPemilik = pemilik;
        this.Saldo = saldo;
    }
    public void Setor(double Jumlah)
    {
        if(Jumlah > 0)
        {
            this.Saldo += Jumlah;
        }
        else
        {
            Console.WriteLine("Setor tidak boleh kurang dari 0");
        }
    }
    public void Tarik(double Jumlah)
    {
        if (Jumlah < this.Saldo)
        {
            this.Saldo -= Jumlah;
        }
        else
        {
            Console.WriteLine("Saldo belum mencukupi");
        }
    }
    public void Tampilkaninfo()
    {
        Console.WriteLine($"No rek : {this.NomerRek}");
        Console.WriteLine($"Nama pemilik : {this.NamaPemilik}");
        Console.WriteLine($"Jumlah saldo : {this.Saldo}");
    }
}