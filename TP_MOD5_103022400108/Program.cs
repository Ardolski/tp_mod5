class HaloGeneric
{
    public static void SapaUser<T>(T name)
    {
        Console.WriteLine($"Halo user {name}");
    }
}

class DataGeneric<T>
{
    private T data;

    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {data}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        HaloGeneric.SapaUser<string>("NamaPraktikan");

        DataGeneric<string> dg = new DataGeneric<string>("123456789"); 
        dg.PrintData();
    }
}
