using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Transactions;

namespace UseCases.Services.Transactions;

public class RecordTransaction : IRecordTransaction
{
    private readonly ITransactionRepository transactionRepository;
    private readonly IProductsRepository productRepository;

    public RecordTransaction(
        ITransactionRepository transactionRepository,
        IProductsRepository productRepository)
    {
        this.transactionRepository = transactionRepository;
        this.productRepository = productRepository;
    }

    public void Execute(string cashierName, int productId, int qty)
    {
        var product = productRepository.GetProductsById(productId);
        if (product != null)
        {
            transactionRepository.Add(
               cashierName,
               productId,
               product.Name,
               product.Price.HasValue ? product.Price.Value : 0,
               product.Quantity.HasValue ? product.Quantity.Value : 0, qty);
        }
    }
}
