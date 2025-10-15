using CoreBusiness.Model;

namespace UseCases.Interface.Transactions;

public interface IGetTodayTransactions
{
    IEnumerable<Transaction> Execute(string cashierName);
}
