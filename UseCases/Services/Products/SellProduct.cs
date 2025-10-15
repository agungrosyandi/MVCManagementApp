using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;
using UseCases.Interface.Transactions;

namespace UseCases.Services.Products;

public class SellProduct : ISellProduct
{
    private readonly IProductsRepository productRepository;
    private readonly IRecordTransaction recordTransactionUseCase;

    public SellProduct(
        IProductsRepository productRepository,
        IRecordTransaction recordTransactionUseCase)
    {
        this.productRepository = productRepository;
        this.recordTransactionUseCase = recordTransactionUseCase;
    }

    public void Execute(string cashierName, int productId, int qtyToSell)
    {
        var product = productRepository.GetProductsById(productId);

        if (product == null)
        {
            return;
        }

        recordTransactionUseCase.Execute(cashierName, productId, qtyToSell);

        product.Quantity -= qtyToSell;

        productRepository.UpdateProducts(productId, product);
    }
}
