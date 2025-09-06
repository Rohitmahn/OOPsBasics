using System;

public class BankAccount
{
    private decimal _balance;

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            _balance += amount;
        else
            throw new ArgumentException("Deposit amount must be positive");
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= _balance)
            _balance -= amount;
        else
            throw new ArgumentException("Invalid withdraw amount");
    }

    public decimal GetBalance()
    {
        return _balance;
    }
}

