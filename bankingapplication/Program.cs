namespace bankingapplication
{
    internal class Program
    {
        public void Main(string[] args)
        {

            string accountHolderName = "Thenusaan";
            int accountNumber = 364236354;
            decimal accountbalance = 26786.25m;

            while (true)
            {
                Console.Clear();

                ShowWelcome();
                ShowMenu();

                Console.WriteLine();

                Console.Write("Choose an option: ");
                int option = int.Parse(Console.ReadLine());
                switch (option)
                {
                    case 1:
                        Console.WriteLine("Viewing Account...");
                        break;
                    case 2:
                        Console.WriteLine("Checking balance...");
                        break;
                    case 3:
                        Console.WriteLine("Depositing Money...");
                        break;

                    case 4:
                        Console.WriteLine("Withdrawing Money...");
                        break;
                    case 5:
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;

                }
            }
        }
        public void ShowWelcome()
            {
                Console.WriteLine("===========================");
                Console.WriteLine("Welcome to the world bank");
                Console.WriteLine("===========================");
            }
        public void ShowMenu()
        {
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. check balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");   
        }
        public double Deposit(double balance)
        {
            Console.Write("Enter deposit amount: ");
            double amount = double.Parse(Console.ReadLine());
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine("Deposit successful!");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
            return balance;
        }
        public double Withdraw(double balance)
        {
            Console.Write("Enter withdrawal amount: ");
            double amount = double.Parse(Console.ReadLine());
            if (amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine("Withdrawal successful!");
                }
                else
                {
                    Console.WriteLine("Insufficient balance!");
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount!");
            }
            return balance;
            Console.ReadKey();
            
        }
    }
}
