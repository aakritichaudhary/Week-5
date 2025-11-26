BankAccount acc = new BankAccount("12345", 5000);

Console.WriteLine("Account Number: " + acc.AccountNumber);

acc.Deposit(1000);
acc.Withdraw(300);

Console.WriteLine("Remaining Balance: " + acc.Balance);
