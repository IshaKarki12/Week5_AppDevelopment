
class Laptop : ElectronicDevice
{
    // Constructor
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    // Extra method
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery turned on.");
    }

    // Overridden method
    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Details:");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: {Price}");
    }
}
