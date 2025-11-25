class Teacher
{
    public string Name { get; set; }

    // Virtual method to allow overriding
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // Sealed method (cannot be overridden)
    public void SalaryInfo()
    {
        Console.WriteLine("Salary is confidential.");
    }
}
