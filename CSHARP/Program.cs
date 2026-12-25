

using System;

class bankAccount
{
    private double balance = 1000;

    public void deposite(int amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("deposited succesfully");
        }
    }

    public void checkBalance()
    {
        Console.WriteLine("my balance is : " + balance);
    }
}

class Program
{
    static void Main()
    {
        bankAccount user = new bankAccount();

        user.deposite(2000);
        user.checkBalance();
    }
}