using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem
{
    public class SavingsAccount : BankAccount
    {
        public double InterestRate { get; set; }

        public SavingsAccount(string accountNumber, string accountHolderName, decimal balance, double interestRate) : base(accountNumber, accountHolderName, balance)
        {
            InterestRate = interestRate;
        }

        public void ApplyInterest()
        {
            decimal interestAmount = (decimal)(InterestRate / 100) * Balance;
            Balance += interestAmount;
            Console.WriteLine("Interest was applied successfully.");
            Console.WriteLine($"Updated Balance: {Balance:C}");            
        }
    }
}
