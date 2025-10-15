using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;

namespace UseCases.Services.Products;

public class ViewSelectedProduct : IViewSelectedProduct
{
    private readonly IProductsRepository productRepository;

    public ViewSelectedProduct(IProductsRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    public Product? Execute(int productId)
    {
        return productRepository.GetProductsById(productId);
    }
}
