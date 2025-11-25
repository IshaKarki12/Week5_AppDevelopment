
class Smartphone : ElectronicDevice
{
    // Constructor
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    // Extra method
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera enabled.");
    }

    // Overridden method
    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Details:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: {Price}");
    }
}
