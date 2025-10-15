using CoreBusiness.Model;

namespace UseCases.Interface.DataStorePluginInterface;

public interface ITransactionRepository
{
    IEnumerable<Transaction> GetByDayAndCashier(string cashierName, DateTime date);

    IEnumerable<Transaction> Search(string cashierName, DateTime startDate, DateTime endDate);

    void Add(string cashierName, int productId, string productName, double price, int beforeQty, int soldQty);
}
