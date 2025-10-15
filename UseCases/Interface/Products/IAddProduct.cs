using CoreBusiness.Model;

namespace UseCases.Interface.Products;

public interface IAddProduct
{
    void Execute(Product product);
}
