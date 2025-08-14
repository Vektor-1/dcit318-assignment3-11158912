using System;

namespace FinanceManagementSystem
{
	public class SavingsAccount : Account
	{
		public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance)
		{

		}

        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
            }
            else
            {
                Balance -= transaction.Amount;
                Console.WriteLine($"[Savings Account] Transaction applied. New balance:{Balance:C}");
            }
        }
    }
}

