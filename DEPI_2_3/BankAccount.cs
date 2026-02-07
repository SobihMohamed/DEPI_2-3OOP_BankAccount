using System;
using System.Collections.Generic;
using System.Text;

namespace DEPI_2_3
{
    public class BankAccount
    {
        public const string BankCode = "BNK001";
        public readonly DateTime CreatedDate;

        private int _accountNumber;
        private string _fullName;
        private string _nationalID;
        private string _phoneNumber;
        private string _address;
        private decimal _balance;

        public int AccountNumber
        {
            get => _accountNumber;
            set => _accountNumber = value;
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty");

                _fullName = value;
            }
        }

        public string NationalID
        {
            get => _nationalID;
            set
            {
                if (!IsValidNationalID(value))
                    throw new ArgumentException("National ID must be exactly 14 digits");

                _nationalID = value;
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (!IsValidPhoneNumber(value))
                    throw new ArgumentException("Phone number must start with 01 and be 11 digits");

                _phoneNumber = value;
            }
        }

        public string Address
        {
            get => _address;
            set => _address = value; 
        }

        public decimal Balance
        {
            get => _balance;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Balance cannot be negative");

                _balance = value;
            }
        }

        public BankAccount()
        {
            CreatedDate = DateTime.Now;
            _balance = 0;
        }

        public BankAccount(string fullName, string nationalID, string phoneNumber, string address, decimal balance)
        {
            CreatedDate = DateTime.Now;

            FullName = fullName;
            NationalID = nationalID;
            PhoneNumber = phoneNumber;
            Address = address;
            Balance = balance;
        }

        public BankAccount(string fullName, string nationalID, string phoneNumber, string address)
            : this(fullName, nationalID, phoneNumber, address, 0)
        {
        }

        public virtual void ShowAccountDetails()
        {
            Console.WriteLine("Account Details");
            Console.WriteLine($"Bank Code   : {BankCode}");
            Console.WriteLine($"Full Name   : {FullName}");
            Console.WriteLine($"National ID : {NationalID}");
            Console.WriteLine($"Phone       : {PhoneNumber}");
            Console.WriteLine($"Address     : {Address}");
            Console.WriteLine($"Balance     : {Balance}");
            Console.WriteLine($"Created At  : {CreatedDate}");
            Console.WriteLine("----------------------------");
        }
        public virtual decimal CalculateInterest()
        {
            return 0;
        }
        public bool IsValidNationalID(string nationalId)
        {
            bool isValid = nationalId.Length == 14 && long.TryParse(nationalId, out _);
            return isValid;
        }

        public bool IsValidPhoneNumber(string phone)
        {
            bool isValid = phone.StartsWith("01") && phone.Length == 11 && long.TryParse(phone, out _);
            return isValid;
        }
    }
}
