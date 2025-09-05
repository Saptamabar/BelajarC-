using BelajarC_.Class;

Kendaraan kendaraan = new Kendaraan("Kendaraan","Suzuki",2004,0);
Kapal kapal = new Kapal("Kapal", "Titanic", 1800,0,100);
Mobil mobil = new Mobil("Mobil", "ferrari", 2004, "P1010A");

Console.WriteLine("Info Kendaraan");
kendaraan.info();
Console.WriteLine();
Console.WriteLine("Info Kapal");
kapal.infokapal();
kapal.nyalakan_mesin();
Console.WriteLine();
Console.WriteLine("Info Mobil");
mobil.infomobil();
mobil.nyalakan_mesin();

//buat sebuah class motor yang mewarisi class kendaraan kemudian tambahkan atribute jenis (motor bebek / sport)
//class motor memiliki method infomotor() yang menampilkan informasi motor