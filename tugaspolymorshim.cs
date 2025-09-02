using System;

// tugas memuat sistem polymorphism
public class Binatang
{
    public virtual void suara()
    {
        Console.WriteLine("suara nya begini...");
    }
}

public class Anjing : Binatang
{
    public override void suara()
    {
        Console.WriteLine("guk guk guk");
    }
}

public class Kucing : Binatang
{
    public override void suara()
    {
        Console.WriteLine("meong meong meong");
    }
}

