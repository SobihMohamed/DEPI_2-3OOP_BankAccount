using DEPI_2_3.Assignment_3;

namespace DEPI_2_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Session 2
            //BankAccount acc1 = new BankAccount(
            //    "Sobih Mohamed",
            //    "30408050103254",
            //    "01225831022",
            //    "Cairo",
            //    9000
            //);

            //BankAccount acc2 = new BankAccount(
            //    "Mostafa Salah",
            //    "30002021234567",
            //    "01198765432",
            //    "Alexandria"
            //);

            //acc1.ShowAccountDetails();
            //acc2.ShowAccountDetails();

            #endregion

            //Console.WriteLine("//////////////////////////");
            //Console.WriteLine("Click any key to show assignment session 3");
            //Console.WriteLine("//////////////////////////");
            //Console.ReadKey();

            #region Session 3
            //SavingAccount savingAccount = new SavingAccount(
            //fullName: "Ahmed Ali",
            //nationalID: "29801011234567",
            //phoneNumber: "01012345678",
            //address: "Cairo",
            //balance: 10000,
            //interestRate: 10
            //);

            //CurrentAccount currentAccount = new CurrentAccount(
            //    fullName: "Mohamed Salah",
            //    nationalID: "30002021234567",
            //    phoneNumber: "01198765432",
            //    address: "Alexandria",
            //    balance: 5000,
            //    overdraftLimit: 2000
            //);

            //List<BankAccount> accounts = new List<BankAccount>();
            //accounts.Add(savingAccount);
            //accounts.Add(currentAccount);

            //foreach (BankAccount acc in accounts)
            //{
            //    acc.ShowAccountDetails();
            //    Console.WriteLine($"Calculated Interest: {acc.CalculateInterest()}");
            //    Console.WriteLine("==============================");
            //}

            //Console.ReadKey();
            #endregion

            #region Session 4
            Bank bank = new Bank("Sobih Bank", "SB001");

            Customer c1 = new Customer("Ahmed Ali", "12345678901234", new DateTime(1995, 5, 1));
            bank.AddCustomer(c1);

            var savings = new SavingAccount2(5000, 0.05m);
            var current = new CurrentAccount2(2000, 1000);

            c1.AddAccount(savings);
            c1.AddAccount(current);

            savings.Deposit(1000);
            current.Withdraw(500);
            savings.TransferTo(current, 700);

            bank.BankReport();

            Console.WriteLine("\nTransactions:");
            savings.ShowTransactions();
            #endregion
        }
    }
}
