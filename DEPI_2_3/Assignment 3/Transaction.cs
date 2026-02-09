using System;
using System.Collections.Generic;
using System.Text;

namespace DEPI_2_3.Assignment_3
{
    public class Transaction
    {
        public string Type { get; }
        public decimal Amount { get; }
        public DateTime Date { get; }

        public Transaction(string type, decimal amount)
        {
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Date} , {Type} , {Amount}";
        }
    }
}
