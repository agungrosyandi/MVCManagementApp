namespace UseCases.Interface.Transactions;

public interface IRecordTransaction
{
    void Execute(string cashierName, int productId, int qty);
}
