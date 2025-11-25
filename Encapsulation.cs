// using System;

// class BankAccount
// {
//     private string accountNumber;
//     private double balance;

//     public string AccountNumber
//     {
//         get { return accountNumber; }
//     }

//     public double Balance
//     {
//         get { return balance; }
//         private set
//         {
//             if (value <= 0)
//                 throw new ArgumentException("Balance cannot be zero or negative.");
//             balance = value;
//         }
//     }

//     public BankAccount(string accountNumber, double initialBalance)
//     {
//         this.accountNumber = accountNumber;
//         Balance = initialBalance;
//     }

//     public void Deposit(double amount)
//     {
//         if (amount <= 0)
//         {
//             Console.WriteLine("Deposit amount must be greater than zero.");
//             return;
//         }
//         balance += amount;
//         Console.WriteLine($"Deposited: {amount}");
//     }

//     public void Withdraw(double amount)
//     {
//         if (amount <= 0)
//         {
//             Console.WriteLine("Withdraw amount must be greater than zero.");
//             return;
//         }

//         if (amount > balance)
//         {
//             Console.WriteLine("Insufficient balance!");
//             return;
//         }

//         balance -= amount;
//         Console.WriteLine($"Withdrawn: {amount}");
//     }
// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         // Take account number from user
//         Console.Write("Enter Account Number: ");
//         string accNumber = Console.ReadLine();

//         // Take initial balance
//         Console.Write("Enter Initial Balance: ");
//         double initialBalance = Convert.ToDouble(Console.ReadLine());

//         // Create object
//         BankAccount acc = new BankAccount(accNumber, initialBalance);

//         Console.WriteLine($"\nAccount Created Successfully!");
//         Console.WriteLine($"Account Number: {acc.AccountNumber}");
//         Console.WriteLine($"Starting Balance: {acc.Balance}\n");

//         // Deposit
//         Console.Write("Enter amount to Deposit: ");
//         double depositAmount = Convert.ToDouble(Console.ReadLine());
//         acc.Deposit(depositAmount);

//         // Withdraw
//         Console.Write("Enter amount to Withdraw: ");
//         double withdrawAmount = Convert.ToDouble(Console.ReadLine());
//         acc.Withdraw(withdrawAmount);

//         // Final Balance
//         Console.WriteLine($"\nRemaining Balance: {acc.Balance}");
//     }
// }
