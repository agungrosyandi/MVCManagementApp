using CoreBusiness.Model;

namespace UseCases.Interface.Products;

public interface IViewProducts
{
    IEnumerable<Product> Execute(bool loadCategory = false);
}
