using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Transactions;

namespace UseCases.Services.Transactions;

public class SearchTransactions : ISearchTransactions
{
    private readonly ITransactionRepository transactionRepository;

    public SearchTransactions(ITransactionRepository transactionRepository)
    {
        this.transactionRepository = transactionRepository;
    }

    public IEnumerable<Transaction> Execute(
        string cashierName,
        DateTime startDate,
        DateTime endDate
        )
    {
        return transactionRepository.Search(cashierName, startDate, endDate);
    }
}
