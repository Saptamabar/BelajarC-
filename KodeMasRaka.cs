class program
{
    public static void Main()
    {
        var sella = new Manager("Sella", 4000000);
        var sapta = new Staf("Sapta", 10000);
        var eka = new Staf("Eka", 10000);
        var raka = new OrangRandom();

        //sella.UbahGaji(sapta, 0);
        //eka.UbahGaji(sapta, 60000);

        //raka.UbahGaji(sapta, 0);
        //sapta.UbahGaji(sella, 0);

        //Console.WriteLine("gaji sella: " + sella.gaji);
        //Console.WriteLine("gaji sapta: " + sapta.KasihTauGaji());
        //Console.WriteLine("orang random tahu gaji sapta adalah " + raka.TanyaGaji(sapta));

        Console.WriteLine("eka tahu gaji sapta adalah " + eka.TanyaGaji(sapta));

    }
}
    

class Karyawan
{
    private string nama;
    public double gaji;
    private bool aktif = true;

    public Karyawan(string nama, double gaji)
    {
        this.nama = nama;
        this.gaji = gaji;
    }

    public void UbahGaji(Karyawan karyawan, double gajiBaru)
    {
        karyawan.MenerimaPerubahanGaji(this, gajiBaru);
    }

    public void MenerimaPerubahanGaji(Karyawan karyawanMemintaPerubahan, double gajiBaru)
    {
        if (karyawanMemintaPerubahan is Manager)
        {
            this.gaji = gajiBaru;
            Console.WriteLine(this.nama + " menerima perubahan gaji menjadi " + gajiBaru);
        }
        else
        {
            Console.WriteLine(this.nama + " tidak menerima perubahan gaji");
        }
    }

    public double KasihTauGaji(Karyawan siapaYangNanya)
    {
        return this.gaji;
    }
}

class Manager : Karyawan
{
    public Manager(string nama, double gaji) : base(nama, gaji) { }
}

class Staf : Karyawan
{
    public Staf(string nama, double gaji) : base(nama, gaji) { }

    public double TanyaGaji(Karyawan karyawan)
    {
        return karyawan.KasihTauGaji(this);
    }
}

class OrangRandom
{
    //public void UbahGaji(Karyawan karyawan, double gajiBaru)
    //{
    //    karyawan.gaji = gajiBaru;
    //}

    //public double TanyaGaji(Karyawan karyawan)
    //{
    //    //return karyawan.KasihTauGaji(this);
    //}
}