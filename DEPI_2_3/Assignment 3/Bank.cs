using System;
using System.Collections.Generic;
using System.Text;

namespace DEPI_2_3.Assignment_3
{
    public class Bank
    {
        public string Name { get; }
        public string BranchCode { get; }

        private List<Customer> _customers = new();

        public Bank(string name, string branchCode)
        {
            Name = name;
            BranchCode = branchCode;
        }

        public void AddCustomer(Customer customer)
        {
            _customers.Add(customer);
        }

        public Customer? FindCustomerByNationalId(string nationalId)
        {
            return _customers.FirstOrDefault(c => c.NationalId == nationalId);
        }

        public List<Customer> SearchByName(string name)
        {
            return _customers
                .Where(c => c.FullName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool RemoveCustomer(Customer customer)
        {
            if (customer.GetTotalBalance() == 0)
            {
                _customers.Remove(customer);
                return true;
            }
            return false;
        }

        public void BankReport()
        {
            Console.WriteLine($"Bank: {Name} and Brach Code : {BranchCode}");
            foreach (var customer in _customers)
            {
                customer.ShowCustomerDetails();
            }
        }
    }
}
