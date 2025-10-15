using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;

namespace UseCases.Services.Products;

public class DeleteProduct : IDeleteProduct
{
    private readonly IProductsRepository productRepository;

    public DeleteProduct(IProductsRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    public void Execute(int productId)
    {
        productRepository.DeleteProducts(productId);
    }
}
