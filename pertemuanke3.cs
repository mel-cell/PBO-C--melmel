using System;

public class pertemuanke3
{
    public static void jalankanTugasKe3()
    {
        Console.WriteLine("Menjalankan tugas dari Pertemuan Ke-3:");
        
        babi("memang ");
        mieayam("aku mau", 15000);

        int[] data = { 1, 2, 3, 4, 5 };
        cetakArray(data);

        int total = HitungTotal(data);
        Console.WriteLine("Total: " + total);
    }
    
    public static void babi(string china)
    {
        Console.WriteLine(china + "dasar china");
    }

    public static void mieayam(string berapa, int harga)
    {
        Console.WriteLine(berapa + "mie ayam dengan harga " + harga);
    }

    // Metode dengan array int dan mencetak isinya
    public static void cetakArray(int[] angka)
    {
        foreach (int i in angka)
        {
            Console.WriteLine(i);
        }
    }

    // Metode menerima array dan mengembalikan jumlah total
    public static int HitungTotal(int[] angka)
    {
        int total = 0;
        foreach (int i in angka)
        {
            total += i;
        }
        return total;
    }
}