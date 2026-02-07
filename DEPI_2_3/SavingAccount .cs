using System;
using System.Collections.Generic;
using System.Text;

namespace DEPI_2_3
{
    public class SavingAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingAccount(string fullName,string nationalID,string phoneNumber,string address,decimal balance, decimal interestRate)
            : base(fullName, nationalID, phoneNumber, address, balance)
        {
            InterestRate = interestRate;
        }

        public override decimal CalculateInterest()
        {
            return Balance * InterestRate / 100;
        }

        public override void ShowAccountDetails()
        {
            base.ShowAccountDetails();
            Console.WriteLine($"Interest Rate : {InterestRate}%");
            Console.WriteLine($"Interest     : {CalculateInterest()}");
        }
    }
}
