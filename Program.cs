class Program
{
    static void Main(string[] args)
    {
        // tugas ke 3
        // pertemuanke3.jalankanTugasKe3();

        //game
        // gay.areyougay();

        // tugas looping plus 2
        loopingplus2.jalankanLoopingPlus2();

        // // tugas pertemuan ke 4
        // Console.WriteLine("=============Tugas Pertemuan Ke-4==============");
        // // memanggil class/obyek, constructor, members, method 
        // Mobil mobilSaya = new Mobil("Toyota", "Zahran", 2020);
        // mobilSaya.TampilkanInfo();

        // // inheritance
        // MobilSport mobilSportSaya = new MobilSport("Ferrari", "488 GTB", 2021, 330);
        // mobilSportSaya.TampilkanInfoSport();

        // // interface
        // Sepeda sepedaSaya = new Sepeda();
        // sepedaSaya.Bergerak();

        // MobilInterface mobilInterfaceSaya = new MobilInterface();
        // mobilInterfaceSaya.Bergerak();

        // // enum
        // Hari hariIni = Hari.Rabu;
        // Console.WriteLine("Hari ini adalah: " + hariIni);

        // // exception handling
        // ExceptionHandlingExample.Bagi(10, 2);
        // ExceptionHandlingExample.Bagi(10, 0);

        // // file handling
        // string namaFile = "contoh.txt";
        // FileHandlingExample.TulisKeFile(namaFile, "Halo, ini adalah file C#.");
        // FileHandlingExample.BacaDariFile(namaFile);

        //tugas polymorphism
        Console.WriteLine("=============Tugas Polymorphism==============");
        Binatang anjingku = new Anjing();
        Binatang kucingku = new Kucing();

        anjingku.suara();
        kucingku.suara();

    }   

    
}