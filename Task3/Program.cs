class Program
{
    static void Main(string[] args)
    {
        // ===========================
        // Part 1: Printer Methods
        // ===========================
        Console.WriteLine("=== Printer Example ===");
        Printer printer = new Printer();

        // Call Print(string)
        printer.Print("Hello World");

        // Call Print(int)
        printer.Print(123);

        // Call Print(string, int)
        printer.Print("Repeat Message", 3);

        Console.WriteLine("\n"); // Add spacing


        // ===========================
        // Part 2: Teacher Methods
        // ===========================
        Console.WriteLine("=== Teacher Example ===");

        // Nepali Teacher
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Sita";
        Console.WriteLine("Name: " + nt.Name);
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine();

        // English Teacher
        EnglishTeacher et = new EnglishTeacher();
        et.Name = "John";
        Console.WriteLine("Name: " + et.Name);
        et.Teaching();   // uses base method
        et.SalaryInfo(); // cannot be overridden
    }
}
