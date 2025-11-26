public class Laptop : ElectronicDevice
{
    public Laptop(string b, double p) : base(b, p) { }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery turned on");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop - Brand: {Brand}, Price: {Price}");
    }
}
