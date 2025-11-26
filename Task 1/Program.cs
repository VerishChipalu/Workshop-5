namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("123456789", 4000);

            Console.WriteLine("Account Number: " + account.AccountNumber);
            Console.WriteLine("Initial Balance: " + account.Balance);


            account.Deposit(1500);
            Console.WriteLine("Balance after deposit of 1500: " + account.Balance);
            account.Withdraw(2000);
            Console.WriteLine("Balance after withdrawal of 2000: " + account.Balance);

            Console.ReadLine();

        }
    }
}
