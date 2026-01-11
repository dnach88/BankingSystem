namespace BankingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintSectionSeparator();
            Console.WriteLine("Welcome to the Banking System!");
            Console.WriteLine();
            Console.WriteLine("Choose an account type:");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Checking Account");
            PrintSectionSeparator();

            string accountTypeSelection;

            do
            {
                Console.Write("Enter your choice: ");
                accountTypeSelection = Console.ReadLine()!.Trim();
            }
            while (accountTypeSelection != "1" && accountTypeSelection != "2");

            BankAccount bankAccount = null!;
            string accountNumber = GenerateAccountNumber();
            string accountHolderName = SetAccountHolderName();
            decimal balance = SetBankAccountAmount();


            if (accountTypeSelection == "1")
            {
                double interestRate = SetInterestRate();

                bankAccount = new SavingsAccount(accountNumber, accountHolderName, balance, interestRate);

                Console.WriteLine("Savings Account created successfully!");
                bankAccount.DisplayAccountInfo();

            }

            if (accountTypeSelection == "2")
            {
                decimal overdraftLimit = SetOverdraftLimit();

                bankAccount = new CheckingAccount(accountNumber, accountHolderName, balance, overdraftLimit);

                Console.WriteLine("Checking Account created successfully!");
                bankAccount.DisplayAccountInfo();
            }


            List<Transaction> transactions = new List<Transaction>();

            bool performAnotherAction = true;

            while (performAnotherAction)
            {

                PrintSectionSeparator();
                Console.WriteLine("Choose an action:");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Apply Interest");
                Console.WriteLine("4. Transaction History");
                Console.WriteLine("5. Exit");
                PrintSectionSeparator();


                string selectedAction;
                do
                {
                    Console.Write("Enter your choice: ");
                    selectedAction = Console.ReadLine()!.Trim();
                }
                while (selectedAction != "1" && selectedAction != "2" && selectedAction != "3" && selectedAction != "4" && selectedAction != "5");


                if (selectedAction == "1")
                {
                    Console.Write("Enter deposit amount: ");
                    decimal depositAmount = AcceptValidDecimalAmountInput();

                    Transaction transaction = new DepositTransaction();
                    
                    transaction.Execute(bankAccount, depositAmount);
                    transactions.Add(transaction);
                    bankAccount.DisplayAccountInfo();
                }
                else if (selectedAction == "2")
                {
                    Console.Write("Enter amount to withdraw: ");
                    decimal withdrawAmount = AcceptValidDecimalAmountInput();

                    Transaction transaction = new WithdrawTransaction();
             
                    transaction.Execute(bankAccount, withdrawAmount);
                    transactions.Add(transaction);
                    bankAccount.DisplayAccountInfo();
                }
                else if (selectedAction == "3")
                {
                    if (bankAccount.GetType().Equals(typeof(SavingsAccount)))
                    {
                        ((SavingsAccount)bankAccount).ApplyInterest();
                        bankAccount.DisplayAccountInfo();
                    }
                    else
                    {
                        PrintSectionSeparator();
                        Console.WriteLine("ERROR: Apply Interest operation is only available for Savings Accounts.");
                        Console.WriteLine("No changes were made to the account:");
                        bankAccount.DisplayAccountInfo();
                    }
                }
                else if (selectedAction == "4")
                {
                    PrintTransactionHistory(transactions);
                }
                else
                {
                    PrintSectionSeparator();
                    Console.WriteLine("Thank you for using our Banking System! Bye!");
                    PrintSectionSeparator();
                    return;
                }


                PrintSectionSeparator();
                Console.Write("Do you want to make new operation? (Y / N): ");

                string userChoiceForNewOperation = Console.ReadLine()!.Trim().ToUpper();

                if (userChoiceForNewOperation == "Y")
                {
                    performAnotherAction = true;
                }
                else
                {
                    performAnotherAction = false;
                }

            }

            PrintSectionSeparator();
            Console.WriteLine("Thank you for using our Banking System! Bye!");
            PrintSectionSeparator();
        }


        public static string GenerateAccountNumber()
        {
            Random random = new Random();
            return "ACC" + random.Next(100000, 1000000).ToString();
        }

        public static string SetAccountHolderName()
        {
            Console.Write("Enter account holder name: ");
            return Console.ReadLine()!.Trim();
        }

        public static decimal SetBankAccountAmount()
        {
            Console.Write("Enter initial deposit amount: ");

            decimal balance;

            while (!decimal.TryParse(Console.ReadLine()!.Trim(), out balance))
            {
                Console.Write("Invalid initial balance. Please enter desired amount again: ");
            }

            if (balance <= 0)
            {
                Console.WriteLine("Balance should be Positive number. Please try again:");
                balance = SetBankAccountAmount();
            }

            return balance;
        }

        public static double SetInterestRate()
        {
            Console.Write("Enter interest rate (e.g., 5 for 5%): ");

            double interestRate;
            
            while (!double.TryParse(Console.ReadLine()!.Trim(), out interestRate))
            {
                Console.Write("Invalid interest rate. Please try again: ");
            }

            if (interestRate <= 0)
            {                
                Console.WriteLine("Interest rate should be Positive number. Please try again:");
                interestRate = SetInterestRate();
            }

            return interestRate;
        }

        public static decimal SetOverdraftLimit()
        {
            Console.Write("Enter overdraft limit: ");

            decimal overdraftLimit;

            while (!decimal.TryParse(Console.ReadLine()!.Trim(), out overdraftLimit))
            {
                Console.Write("Invalid overdraft limit. Please try again: ");
            }

            if (overdraftLimit <= 0)
            {
                Console.WriteLine("Overdraft Limit should be Positive number. Please try again:");
                overdraftLimit = SetOverdraftLimit();
            }

            return overdraftLimit;
        }

        public static decimal AcceptValidDecimalAmountInput()
        {
            decimal amount;

            while (!decimal.TryParse(Console.ReadLine()!.Trim(), out amount))
            {
                Console.Write("Invalid amount. Please try again: ");
            }

            if (amount <= 0)
            {
                Console.WriteLine("Amount should be Positive number. Please try again:");
                amount = AcceptValidDecimalAmountInput();
            }
            return amount;
        }

        public static void PrintTransactionHistory(IList<Transaction> transactions)
        {
            Console.WriteLine("Your transaction history:");
            foreach (var transaction in transactions)
            {
                Console.WriteLine($"Transaction number: {transaction.GetHashCode()}, type: {transaction.GetType()}");
            }
        }

        public static void PrintSectionSeparator()
        {
            Console.WriteLine("-----------------------------------------------");
        }
    }
}
