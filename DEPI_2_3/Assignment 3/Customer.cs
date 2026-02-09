

namespace DEPI_2_3.Assignment_3
{
    public class Customer
    {
        private static int _idCounter = 1;

        public int Id { get; }
        public string FullName { get; private set; }
        public string NationalId { get; }
        public DateTime DateOfBirth { get; private set; }

        private List<BankAccountAbstracted> _accounts = new();

        public Customer(string fullName, string nationalId, DateTime dob)
        {
            Id = _idCounter++;
            FullName = fullName;
            NationalId = nationalId;
            DateOfBirth = dob;
        }

        public void UpdateDetails(string fullName, DateTime dob)
        {
            FullName = fullName;
            DateOfBirth = dob;
        }

        public void AddAccount(BankAccountAbstracted account)
        {
            _accounts.Add(account);
        }

        public decimal GetTotalBalance()
        {
            return _accounts.Sum(a => a.Balance);
        }

        public void ShowCustomerDetails()
        {
            Console.WriteLine($"Name : {FullName} and ID: {Id})");
            foreach (var acc in _accounts)
            {
                acc.ShowAccountDetails();
            }
            Console.WriteLine($"Total Balance: {GetTotalBalance()}");
        }

        public List<BankAccountAbstracted> Accounts => _accounts.ToList();
    }
}
