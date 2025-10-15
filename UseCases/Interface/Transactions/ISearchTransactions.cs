using CoreBusiness.Model;

namespace UseCases.Interface.Transactions;

public interface ISearchTransactions
{
    IEnumerable<Transaction> Execute(string cashierName, DateTime startDate, DateTime endDate);
}
