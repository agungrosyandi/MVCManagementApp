using CoreBusiness.Model;

namespace UseCases.Interface.Products;

public interface IEditProduct
{
    void Execute(int productId, Product product);
}
