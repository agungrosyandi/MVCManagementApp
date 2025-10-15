using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;

namespace UseCases.Services.Products;

public class ViewProducts : IViewProducts
{
    private readonly IProductsRepository productRepository;

    public ViewProducts(IProductsRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    public IEnumerable<Product> Execute(bool loadCategory = false)
    {
        return productRepository.GetProducts(loadCategory);
    }
}
