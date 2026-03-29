class HaloGeneric
{
    public static void SapaUser<T>(T name)
    {
        Console.WriteLine($"Halo user {name}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric.SapaUser<string>("NamaPraktikan");
    }
}