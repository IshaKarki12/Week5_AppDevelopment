class Program
{
    static void Main(string[] args)
    {
        // Create store object
        ElectronicsStore store = new ElectronicsStore();

        // Create Laptop and Smartphone objects
        Laptop laptop = new Laptop("Dell", 1200);
        Smartphone phone = new Smartphone("Samsung", 800);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Display all device details + child-specific methods
        store.ShowAllDeviceDetails();
    }
}
