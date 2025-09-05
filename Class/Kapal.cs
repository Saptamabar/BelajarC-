using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BelajarC_.Class
{
    internal class Kapal : Kendaraan
    {
        public int KapasitasPenumpang;

        public Kapal(string Nama, string Merk, int Tahun, int JumlahPintu, int kapasitas) : base(Nama, Merk, Tahun, JumlahPintu)
        {
            this.KapasitasPenumpang = kapasitas;
        }

        public void infokapal()
        {
            Console.WriteLine($"Nama kendaraan : {this.nama}");
            Console.WriteLine($"Merk kendaraan : {this.merk}");
            Console.WriteLine($"Tahun Pembuatan : {this.tahun_buat}");
            Console.WriteLine($"Kapasitas : {this.KapasitasPenumpang}");
        }
    }
}
