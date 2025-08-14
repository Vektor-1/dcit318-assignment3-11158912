using System;

namespace FinanceManagementSystem
{
	public class FinanceApp
	{
		private List<Transaction> _transactions = new();

		public void Run()
		{
			SavingsAccount account = new("SA-12345", 1000m);

			var t1 = new Transaction(1, DateTime.Now, 150m, "Groceries");
			var t2 = new Transaction(2, DateTime.Now, 200m, "Utilies");
			var t3 = new Transaction(3, DateTime.Now, 300m, "Entertainment");


			ITransactionProcessor mobileMoney = new MobileMoneyProcessor();
			ITransactionProcessor bankTransfer = new BankTransferProcessor();
			ITransactionProcessor cryptoTransfer = new CryptoWalletProcessor();

			mobileMoney.Process(t1);
			bankTransfer.Process(t2);
			cryptoTransfer.Process(t3);

			account.ApplyTransaction(t1);
			account.ApplyTransaction(t2);
			account.ApplyTransaction(t3);

			_transactions.Add(t1);
			_transactions.Add(t2);
			_transactions.Add(t3);

            Console.WriteLine("\nAll Transactions Recorded:");

            foreach (var tr in _transactions)
            {
                Console.WriteLine($"ID: {tr.Id}, Date: {tr.Date}, Amount: {tr.Amount:C}, Category: {tr.Category}");
            }
        }
	}
}

