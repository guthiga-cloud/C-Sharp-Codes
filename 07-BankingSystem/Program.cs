using System;
using System.Collections.Generic;

namespace BankingSystem
{
    class Account
    {
        public int AccountNumber { get; set; }
        public string HolderName { get; set; }
        public double Balance { get; private set; }
        public List<Transaction> Transactions { get; set; }
        
        public Account(int accountNumber, string holderName, double initialDeposit)
        {
            AccountNumber = accountNumber;
            HolderName = holderName;
            Balance = initialDeposit;
            Transactions = new List<Transaction>();
            AddTransaction("Account Created", initialDeposit);
        }
        
        public void Deposit(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive!");
            Balance += amount;
            AddTransaction("Deposit", amount);
            Console.WriteLine($"✓ Deposited ${amount:F2}. New balance: ${Balance:F2}");
        }
        
        public void Withdraw(double amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive!");
            if (amount > Balance) throw new InvalidOperationException("Insufficient funds!");
            Balance -= amount;
            AddTransaction("Withdrawal", amount);
            Console.WriteLine($"✓ Withdrew ${amount:F2}. New balance: ${Balance:F2}");
        }
        
        public void Transfer(Account target, double amount)
        {
            Withdraw(amount);
            target.Deposit(amount);
            AddTransaction($"Transfer to {target.AccountNumber}", -amount);
            Console.WriteLine($"✓ Transferred ${amount:F2} to account {target.AccountNumber}");
        }
        
        private void AddTransaction(string type, double amount)
        {
            Transactions.Add(new Transaction(type, amount, DateTime.Now));
        }
        
        public void ShowTransactionHistory()
        {
            Console.WriteLine($"\n=== Transaction History for {HolderName} (Account: {AccountNumber}) ===");
            foreach (var transaction in Transactions)
            {
                Console.WriteLine(transaction);
            }
            Console.WriteLine($"Current Balance: ${Balance:F2}");
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"\nAccount: {AccountNumber}");
            Console.WriteLine($"Holder: {HolderName}");
            Console.WriteLine($"Balance: ${Balance:F2}");
        }
    }
    
    class Transaction
    {
        public string Type { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        
        public Transaction(string type, double amount, DateTime date)
        {
            Type = type;
            Amount = amount;
            Date = date;
        }
        
        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd HH:mm:ss} | {Type,-15} | ${Amount,10:F2}";
        }
    }
    
    class Bank
    {
        private Dictionary<int, Account> accounts = new Dictionary<int, Account>();
        private int nextAccountNumber = 1001;
        
        public void CreateAccount(string holderName, double initialDeposit)
        {
            int accountNumber = nextAccountNumber++;
            Account account = new Account(accountNumber, holderName, initialDeposit);
            accounts.Add(accountNumber, account);
            Console.WriteLine($"✓ Account created successfully! Account Number: {accountNumber}");
        }
        
        public Account FindAccount(int accountNumber)
        {
            if (accounts.TryGetValue(accountNumber, out Account account))
                return account;
            throw new KeyNotFoundException("Account not found!");
        }
        
        public void DisplayAllAccounts()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found!");
                return;
            }
            
            Console.WriteLine("\n=== All Accounts ===");
            foreach (var account in accounts.Values)
            {
                account.DisplayInfo();
            }
        }
        
        public void ShowTotalBankBalance()
        {
            double total = 0;
            foreach (var account in accounts.Values)
            {
                total += account.Balance;
            }
            Console.WriteLine($"\nTotal Bank Balance: ${total:F2}");
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();
            
            while (true)
            {
                Console.WriteLine("\n=== BANKING SYSTEM ===");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Check Balance");
                Console.WriteLine("6. Transaction History");
                Console.WriteLine("7. All Accounts");
                Console.WriteLine("8. Total Bank Balance");
                Console.WriteLine("9. Exit");
                Console.Write("Choose option: ");
                
                string choice = Console.ReadLine();
                
                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Holder Name: ");
                            string name = Console.ReadLine();
                            Console.Write("Initial Deposit: $");
                            double deposit = double.Parse(Console.ReadLine());
                            bank.CreateAccount(name, deposit);
                            break;
                        case "2":
                            Console.Write("Account Number: ");
                            int accNum = int.Parse(Console.ReadLine());
                            Console.Write("Amount to deposit: $");
                            double amount = double.Parse(Console.ReadLine());
                            bank.FindAccount(accNum).Deposit(amount);
                            break;
                        case "3":
                            Console.Write("Account Number: ");
                            accNum = int.Parse(Console.ReadLine());
                            Console.Write("Amount to withdraw: $");
                            amount = double.Parse(Console.ReadLine());
                            bank.FindAccount(accNum).Withdraw(amount);
                            break;
                        case "4":
                            Console.Write("Your Account Number: ");
                            int fromAcc = int.Parse(Console.ReadLine());
                            Console.Write("Target Account Number: ");
                            int toAcc = int.Parse(Console.ReadLine());
                            Console.Write("Amount to transfer: $");
                            amount = double.Parse(Console.ReadLine());
                            bank.FindAccount(fromAcc).Transfer(bank.FindAccount(toAcc), amount);
                            break;
                        case "5":
                            Console.Write("Account Number: ");
                            accNum = int.Parse(Console.ReadLine());
                            bank.FindAccount(accNum).DisplayInfo();
                            break;
                        case "6":
                            Console.Write("Account Number: ");
                            accNum = int.Parse(Console.ReadLine());
                            bank.FindAccount(accNum).ShowTransactionHistory();
                            break;
                        case "7":
                            bank.DisplayAllAccounts();
                            break;
                        case "8":
                            bank.ShowTotalBankBalance();
                            break;
                        case "9":
                            Console.WriteLine("Thank you for banking with us!");
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
