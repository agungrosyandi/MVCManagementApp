using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;

namespace UseCases.Services.Products;

public class EditProduct : IEditProduct
{
    private readonly IProductsRepository productRepository;

    public EditProduct(IProductsRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    public void Execute(int productId, Product product)
    {
        productRepository.UpdateProducts(productId, product);
    }
}
