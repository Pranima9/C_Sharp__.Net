class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("ACC-1001", 500);
        Console.WriteLine($"Account Number: {account.AccountNumber}");

        account.Deposit(250);
        account.Withdraw(100);
        Console.WriteLine($"Remaining Balance: {account.Balance}");
    }
}