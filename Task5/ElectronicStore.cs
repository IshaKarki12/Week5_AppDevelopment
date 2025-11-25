
class ElectronicsStore
{
    // List to maintain ElectronicDevice objects
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    // Add a device to the store
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to the store.");
    }

    // Remove a device from the store
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
        {
            Console.WriteLine($"{device.Brand} removed from the store.");
        }
        else
        {
            Console.WriteLine("Device not found in the store.");
        }
    }

    // Show all device details
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- All Devices in Electronics Store ---");

        foreach (var device in devices)
        {
            device.ShowInfo(); // Polymorphism (calls overridden method)

            // Downcasting to call child-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
