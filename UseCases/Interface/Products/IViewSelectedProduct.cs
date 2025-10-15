using CoreBusiness.Model;

namespace UseCases.Interface.Products;

public interface IViewSelectedProduct
{
    Product? Execute(int productId);
}
