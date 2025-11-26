public class Smartphone : ElectronicDevice
{
    public Smartphone(string b, double p) : base(b, p) { }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone - Brand: {Brand}, Price: {Price}");
    }
}
