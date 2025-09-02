// using System;
// using System.IO;

// // membahas secaa rinci mengenai oop, class/obyek, class members, constructors, properties, methods, fields, access modifiers, inheritance, polymorphism, abstraction, interfaces, enum, files, exception

// // class/obyek
// public class Mobil
// {
//     // class members
//     public string merk;
//     public string model;
//     public int tahun;

//     // constructor
//     public Mobil(string merk, string model, int tahun)
//     {
//         this.merk = merk;
//         this.model = model;
//         this.tahun = tahun;
//     }

//     // method
//     public void TampilkanInfo()
//     {
//         Console.WriteLine("Merk: " + merk + ", Model: " + model + ", Tahun: " + tahun);
//     }
// }

// // inheritance
// public class MobilSport : Mobil
// {
//     public int kecepatanMaks;
//     public MobilSport(string merk, string model, int tahun, int kecepatanMaks) : base(merk, model, tahun)
//     {
//         this.kecepatanMaks = kecepatanMaks;
//     }
//     public void TampilkanInfoSport()
//     {
//         TampilkanInfo();
//         Console.WriteLine("Kecepatan Maks: " + kecepatanMaks + " km/h");
//     }
// }

// // interface
// public interface IBergerak
// {
//     void Bergerak();
// }
// public class Sepeda : IBergerak
// {
//     public void Bergerak()
//     {
//         Console.WriteLine("Sepeda bergerak dengan mengayuh pedal.");
//     }
// }
// public class MobilInterface : IBergerak
// {
//     public void Bergerak()
//     {
//         Console.WriteLine("Mobil bergerak dengan mesin.");
//     }
// }

// // enum
// public enum Hari
// {
//     Senin,
//     Selasa,
//     Rabu,
//     Kamis,
//     Jumat,
//     Sabtu,
//     Minggu
// }
// public class EnumExample
// {
//     public static void TampilkanHari(Hari hari)
//     {
//         Console.WriteLine("Hari ini adalah: " + hari);
//     }
// }

// // exception handling
// public class ExceptionHandlingExample
// {
//     public static void Bagi(int a, int b)
//     {
//         try
//         {
//             int hasil = a / b;
//             Console.WriteLine("Hasil: " + hasil);
//         }
//         catch (DivideByZeroException ex)
//         {
//             Console.WriteLine("Error: Tidak bisa membagi dengan nol. " + ex.Message);
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("Error: " + ex.Message);
//         }
//         finally
//         {
//             Console.WriteLine("Operasi pembagian selesai.");
//         }
//     }
// }

// // file handling
// public class FileHandlingExample
// {
//     public static void TulisKeFile(string namaFile, string isi)
//     {
//         System.IO.File.WriteAllText(namaFile, isi);
//         Console.WriteLine("Berhasil menulis ke file: " + namaFile);
//     }
//     public static void BacaDariFile(string namaFile)
//     {
//         if (System.IO.File.Exists(namaFile))
//         {
//             string isi = System.IO.File.ReadAllText(namaFile);
//             Console.WriteLine("Isi file " + namaFile + ": " + isi);
//         }
//         else
//         {
//             Console.WriteLine("File tidak ditemukan: " + namaFile);
//         }
//     }
// }

// // access modifiers: public, private, protected, internal
// public class AccessModifierExample
// {
//     public string publik = "Ini adalah variabel publik.";
//     private string privat = "Ini adalah variabel privat.";
//     protected string protekted = "Ini adalah variabel protekted.";
//     internal string internalVar = "Ini adalah variabel internal.";

//     public void TampilkanVariabel()
//     {
//         Console.WriteLine(publik);
//         Console.WriteLine(privat);
//         Console.WriteLine(protekted);
//         Console.WriteLine(internalVar);
//     }
// }

// // abstraction
// public abstract class Hewan
// {
//     public abstract void Suara();
// }

// public class Anjing : Hewan
// {
//     public override void Suara()
//     {
//         Console.WriteLine("Anjing menggonggong.");
//     }
// }
// public class Kucing : Hewan
// {
//     public override void Suara()
//     {
//         Console.WriteLine("Kucing mengeong.");
//     }
// }

// // polymorphism
// public class PolymorphismExample
// {
//     public static void TampilkanSuara(Hewan hewan)
//     {
//         hewan.Suara();
//     }
// }


