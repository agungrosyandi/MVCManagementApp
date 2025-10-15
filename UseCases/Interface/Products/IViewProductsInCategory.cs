using CoreBusiness.Model;

namespace UseCases.Interface.Products;

public interface IViewProductsInCategory
{
    IEnumerable<Product> Execute(int categoryId);
}
