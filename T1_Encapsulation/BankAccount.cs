using System;

public class BankAccount
{
    // Private fields - hidden from outside
    private string accountNumber;
    private double balance;

    // Constructor - used to set the account number (read-only property)
    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;
        if (initialBalance > 0)
            balance = initialBalance;
    }

    // Property: only 'get' - can't be changed after creation
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Property: private 'set' - only this class can change balance
    // and we never allow 0 or negative values
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
        }
    }

    // Deposit money
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
            return;
        }
        Balance += amount;
        Console.WriteLine($"Deposited {amount}. New balance: {Balance}");
    }

    // Withdraw money
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than 0.");
            return;
        }
        if (amount > Balance)
        {
            Console.WriteLine("Insufficient funds.");
            return;
        }
        Balance -= amount;
        Console.WriteLine($"Withdrew {amount}. New balance: {Balance}");
    }
}