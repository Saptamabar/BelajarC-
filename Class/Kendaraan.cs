using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BelajarC_.Class
{
    internal class Kendaraan
    {
        public string nama;
        public string merk;
        public int tahun_buat;
        public int jumlah_pintu;

        public Kendaraan(string Nama, string Merk, int Tahun, int JumlahPintu)
        {
            this.nama = Nama;
            this.merk = Merk;
            this.tahun_buat = Tahun;
            this.jumlah_pintu = JumlahPintu;
        }

        public void info()
        {
            Console.WriteLine($"Nama kendaraan : {this.nama}");
            Console.WriteLine($"Merk kendaraan : {this.merk}");
            Console.WriteLine($"Tahun Pembuatan : {this.tahun_buat}");
            Console.WriteLine($"Jumlah Pintu : {this.jumlah_pintu}");
        }
        public void nyalakan_mesin()
        {
            Console.WriteLine($"{this.nama} sedang menyalakan mesin");
        }
    }
}
