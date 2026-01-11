using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem
{
    public class WithdrawTransaction : Transaction
    {
        public override void Execute(BankAccount bankAccount, decimal amount)
        {
            bankAccount.Withdraw(amount);
        }
    }
}
