class Program
{
    static void Main(string[] args)
    {
        // Create BankAccount object
        BankAccount account = new BankAccount("ACC12345", 1000);

        // Display account number
        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        // Deposit
        account.Deposit(500);
        Console.WriteLine("Balance after deposit: " + account.Balance);

        // Withdraw
        account.Withdraw(300);
        Console.WriteLine("Balance after withdrawal: " + account.Balance);
    }
}
