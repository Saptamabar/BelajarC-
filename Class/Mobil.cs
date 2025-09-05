using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BelajarC_.Class
{
    internal class Mobil : Kendaraan
    {
        public string PlatNomer;

        public Mobil(string Nama, string Merk, int Tahun, string Platnomer, int jumlah_pintu = 4) : base(Nama, Merk, Tahun, jumlah_pintu) 
        {
            this.PlatNomer = Platnomer;
        }

        public void infomobil()
        {
            Console.WriteLine($"Nama kendaraan : {this.nama}");
            Console.WriteLine($"Merk kendaraan : {this.merk}");
            Console.WriteLine($"Tahun Pembuatan : {this.tahun_buat}");
            Console.WriteLine($"Jumlah Pintu : {this.jumlah_pintu}");
            Console.WriteLine($"Plat Nomer : {this.PlatNomer}");
        }
    }
}
