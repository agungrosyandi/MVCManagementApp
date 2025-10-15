using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;
using UseCases.Interface.Products;

namespace UseCases.Services.Products;

public class ViewProductsInCategory : IViewProductsInCategory
{
    private readonly IProductsRepository productRepository;

    public ViewProductsInCategory(IProductsRepository productRepository)
    {
        this.productRepository = productRepository;
    }

    public IEnumerable<Product> Execute(int categoryId)
    {
        return productRepository.GetProductByCategoryId(categoryId);
    }
}
