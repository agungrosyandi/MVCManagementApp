using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Transactions;

namespace UseCases.Services.Transactions;

public class GetTodayTransactions : IGetTodayTransactions
{
    private readonly ITransactionRepository transactionRepository;

    public GetTodayTransactions(ITransactionRepository transactionRepository)
    {
        this.transactionRepository = transactionRepository;
    }

    public IEnumerable<Transaction> Execute(string cashierName)
    {
        return transactionRepository.GetByDayAndCashier(cashierName, DateTime.UtcNow);
    }
}
