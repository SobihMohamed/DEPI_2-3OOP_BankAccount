using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace DEPI_2_3.Assignment_3
{
    public abstract class BankAccountAbstracted
    {
        private static int _accountCounter = 2000;

        public int AccountNumber { get; }
        public decimal Balance { get; protected set; }
        public DateTime DateOpened { get; }

        protected List<Transaction> _transactions = new();

        protected BankAccountAbstracted(decimal initialBalance)
        {
            AccountNumber = ++_accountCounter;
            Balance = initialBalance;
            DateOpened = DateTime.Now;
        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
            _transactions.Add(new Transaction("Deposit", amount));
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                _transactions.Add(new Transaction("Withdraw", amount));
                return true;
            }
            return false;
        }

        public void TransferTo(BankAccountAbstracted target, decimal amount)
        {
            if (Withdraw(amount))
            {
                target.Deposit(amount);
                _transactions.Add(new Transaction("Transfer", amount));
            }
        }

        public abstract decimal CalculateInterest();

        public virtual void ShowAccountDetails()
        {
            Console.WriteLine($"Account : {AccountNumber} adn Balance: {Balance}");
        }

        public void ShowTransactions()
        {
            foreach (var t in _transactions)
                Console.WriteLine(t);
        }
    }
}
