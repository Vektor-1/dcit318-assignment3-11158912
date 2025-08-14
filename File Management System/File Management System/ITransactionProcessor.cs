using System;
namespace FinanceManagementSystem
{
    public record Transaction(
        int Id,
        DateTime Date,
        decimal Amount,
        string Category
    );

    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }
}

