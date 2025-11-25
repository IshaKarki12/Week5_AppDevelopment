
class Printer
{
    // Method 1: Print string message
    public void Print(string message)
    {
        Console.WriteLine("Message: " + message);
    }

    // Method 2: Print integer number
    public void Print(int number)
    {
        Console.WriteLine("Number: " + number);
    }

    // Method 3: Print string message multiple times
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}
