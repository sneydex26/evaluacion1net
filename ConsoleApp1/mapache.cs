public class Mapache : Animal, Imascotas
{
    public override void HacerSonido()
    {
        Console.WriteLine($"{Nombre} hace gestos tiernos");
    }

    public void jugar()
    {
        Console.WriteLine($"{Nombre} esta trepando una rama");
    }

}