using System;
using System.Collections.Generic;
using System.Text;

namespace DEPI_2_3.Assignment_3
{
    public class SavingAccount2 : BankAccountAbstracted
    {
        public decimal InterestRate { get; }

        public SavingAccount2(decimal balance, decimal interestRate)
            : base(balance)
        {
            InterestRate = interestRate;
        }

        public override decimal CalculateInterest()
        {
            return Balance * InterestRate;
        }

        public override void ShowAccountDetails()
        {
            base.ShowAccountDetails();
            Console.WriteLine($"Interest Rate: {InterestRate}");
        }
    }
}
