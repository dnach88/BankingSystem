using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem
{
    public class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit { get; set; }

        public CheckingAccount(string accountNumber, string accountHolderName, decimal balance, decimal overdraftLimit) : base(accountNumber, accountHolderName, balance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                if (amount <= OverdraftLimit)
                {
                    Balance -= amount;
                }
                else
                {
                    Console.WriteLine($"ERROR: Entered amount exceeds the Overdraft Limit of {OverdraftLimit:C}. No changes were made to the account.");
                }
            }
            else
            {
                Console.WriteLine($"ERROR: Not enough Balance. Current balance is: {Balance:C}");
            }
        }
    
    }
}
