class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car car = new Car();
        car.Brand = "Toyota";
        car.Speed = 180;
        car.Seats = 5;

        Console.WriteLine("----- Car Details -----");
        car.Start();
        car.DisplayInfo();
        car.Stop();


        // Motorcycle object
        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 120;
        bike.HasCarrier = true;

        Console.WriteLine("\n----- Motorcycle Details -----");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}
