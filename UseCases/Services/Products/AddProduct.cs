using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;

namespace UseCases.Services.Products;

public class AddProduct : IAddProduct
{
    private readonly IProductsRepository productRepository;

    public AddProduct(IProductsRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    public void Execute(Product product)
    {
        productRepository.AddProduct(product);
    }
}
