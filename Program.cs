using OOPsBasics;

public class Program
{
    public static void Main()
    {
        var bankAccount = new BankAccount();
        bankAccount.Deposit(100);
        bankAccount.Withdraw(30);
        Console.WriteLine($"Currrent Balance :{ bankAccount.GetBalance()}");

        var emp=new Employee();
        emp.Id = 1;
        emp.Name = "John Doe";
        Console.WriteLine($"Employee Details are: Emp Id:{emp.Id}, Emp Name: {emp.Name}, Department: {emp.Department}");

        var bShelf = new BookShelf();
        bShelf[0]="C# Programming";
        bShelf[1]="Learn Java";
        Console.WriteLine($"Book at BookShelf 0th position : {bShelf[0]}");
        Console.WriteLine($"Book at 1st Bookshelf is : {bShelf[1]}");

    }
}
