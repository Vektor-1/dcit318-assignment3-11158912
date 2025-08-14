using System;

namespace FinanceManagementSystem
{
	public class Account
	{
		public string AccountNumber { get; protected set; }
		public decimal Balance { get; protected set; }

		public Account(string accountNumber, decimal initialBalance)
		{
			AccountNumber = accountNumber;
			Balance = initialBalance;
		}

		public virtual void ApplyTransaction(Transaction transaction)
		{
			Balance -= transaction.Amount;
			Console.WriteLine($"[Account] Transaction applied. New balance: {Balance:C}");
		}
	}
}

