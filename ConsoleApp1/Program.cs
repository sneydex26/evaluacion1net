using System;   

class Program
{
    static void Main(string[] args)
    {
        Mapache oscar= new Mapache();
        oscar.Nombre="Oscar";

        oscar.comer();
        oscar.dormir();
        oscar.HacerSonido();
        oscar.jugar();

        Console.ReadLine();
    }
}
