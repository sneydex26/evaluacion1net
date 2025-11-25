public abstract class Animal
{
    public string Nombre { get; set;}
    public void comer()
    {
        Console.WriteLine($"{Nombre} esta comiendo fruta");
    }

    public void dormir()
    {
        Console.WriteLine($"{Nombre} esta durmiendo en el arbol");
    }

    public abstract void HacerSonido();
}