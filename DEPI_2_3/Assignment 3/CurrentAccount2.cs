using System;
using System.Collections.Generic;
using System.Text;

namespace DEPI_2_3.Assignment_3
{
    public class CurrentAccount2 : BankAccountAbstracted
    {
        public decimal OverdraftLimit { get; }

        public CurrentAccount2(decimal balance, decimal overdraft)
            : base(balance)
        {
            OverdraftLimit = overdraft;
        }

        public override bool Withdraw(decimal amount)
        {
            if (Balance + OverdraftLimit >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }

        public override decimal CalculateInterest()
        {
            return 0;
        }

        public override void ShowAccountDetails()
        {
            base.ShowAccountDetails();
            Console.WriteLine($"Limit: {OverdraftLimit}");
        }
    }
}
